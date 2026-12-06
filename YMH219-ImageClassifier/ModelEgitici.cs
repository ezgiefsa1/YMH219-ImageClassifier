using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.ML;
using Microsoft.ML.Vision;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// ML.NET ile görüntü sınıflandırma modelini kodla eğitir (transfer learning).
    /// Önceden ImageNet üzerinde eğitilmiş ResNet-50 ağının son katmanı,
    /// bizim kategorilerimize göre yeniden eğitilir. Model Builder da arka planda aynı yöntemi kullanır.
    /// </summary>
    public class ModelEgitici
    {
        /// <summary>Verinin ne kadarının test (doğrulama) için ayrılacağı.</summary>
        public const double TestOrani = 0.2;

        private readonly MLContext _ml;
        private readonly string _calismaKlasoru;
        private readonly GorselHazirlayici _hazirlayici;

        public ModelEgitici(string calismaKlasoru)
        {
            _calismaKlasoru = calismaKlasoru;
            _ml = new MLContext(seed: 1);   // sabit seed: aynı veriyle aynı bölme ve sonuç
            // ResNet ağ dosyası (~100 MB) ilk eğitimde buraya indirilir, sonraki eğitimlerde tekrar indirilmez.
            _ml.TempFilePath = Path.Combine(calismaKlasoru, "AgDosyalari");
            _hazirlayici = new GorselHazirlayici(Path.Combine(calismaKlasoru, "DonusturulenGorseller"));
        }

        public ImageClassificationTrainer.Architecture Mimari { get; set; } = ImageClassificationTrainer.Architecture.ResnetV250;

        public int EpochSayisi { get; set; } = 50;

        /// <summary>
        /// Modeli eğitir, test verisiyle doğruluğunu ölçer ve .zip olarak kaydeder.
        /// Uzun sürdüğü için arayüzde Task.Run ile arka planda çağrılmalıdır.
        /// </summary>
        /// <param name="ilerleme">Eğitim sırasında üretilen mesajlar (log kutusuna yazılır).</param>
        public EgitimSonucu Egit(VeriSeti veriSeti, string modelYolu, IProgress<string> ilerleme)
        {
            if (veriSeti == null) throw new ArgumentNullException(nameof(veriSeti));
            var sure = Stopwatch.StartNew();

            // 1) Görselleri hazırla (JPEG olmayanlar dönüştürülür, bozuk dosyalar atlanır)
            ilerleme?.Report("Veri seti: " + veriSeti);
            var girdiler = new List<GoruntuGirdisi>();
            foreach (var g in veriSeti.Gorseller)
            {
                try
                {
                    girdiler.Add(new GoruntuGirdisi { GorselYolu = _hazirlayici.Hazirla(g.GorselYolu), Etiket = g.Etiket });
                }
                catch (InvalidDataException ex)
                {
                    ilerleme?.Report("Atlandı: " + ex.Message);
                }
            }

            // 2) Veriyi karıştır ve eğitim / test olarak ayır
            IDataView tumVeri = _ml.Data.ShuffleRows(_ml.Data.LoadFromEnumerable(girdiler), seed: 1);
            var bolme = _ml.Data.TrainTestSplit(tumVeri, testFraction: TestOrani, seed: 1);

            // 3) Ön işleme: etiketi sayısal anahtara çevir, görselin baytlarını dosyadan oku
            var onIsleme = _ml.Transforms.Conversion.MapValueToKey(outputColumnName: "EtiketAnahtari", inputColumnName: nameof(GoruntuGirdisi.Etiket))
                .Append(_ml.Transforms.LoadRawImageBytes(outputColumnName: "Gorsel", imageFolder: null, inputColumnName: nameof(GoruntuGirdisi.GorselYolu)));
            var onIslemeModeli = onIsleme.Fit(tumVeri);
            IDataView egitimVerisi = onIslemeModeli.Transform(bolme.TrainSet);
            IDataView testVerisi = onIslemeModeli.Transform(bolme.TestSet);

            // 4) Eğitici: ImageClassificationTrainer (TensorFlow tabanlı transfer learning)
            AgDosyasiniHazirla(ilerleme);
            string egitimKlasoru = Path.Combine(_calismaKlasoru, "Egitim");
            KlasoruSil(egitimKlasoru);   // önceki eğitimin önbelleği yeni veriyle karışmasın

            var secenekler = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = "Gorsel",
                LabelColumnName = "EtiketAnahtari",
                ValidationSet = testVerisi,
                Arch = Mimari,
                Epoch = EpochSayisi,
                BatchSize = 10,
                LearningRate = 0.01f,
                TestOnTrainSet = false,
                WorkspacePath = egitimKlasoru,
                MetricsCallback = m => ilerleme?.Report(MetrigiYaziyaCevir(m))
            };

            var egitimPipeline = _ml.MulticlassClassification.Trainers.ImageClassification(secenekler)
                .Append(_ml.Transforms.Conversion.MapKeyToValue(outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel"));

            ilerleme?.Report($"Eğitim başladı ({Mimari}, en fazla {EpochSayisi} epoch). İlk eğitimde ağ dosyası indirilir, birkaç dakika sürebilir...");
            var egitimModeli = egitimPipeline.Fit(egitimVerisi);

            // Ön işleme + eğitilen model tek bir model olarak birleşir: tahminde sadece dosya yolu vermek yeterli
            ITransformer model = onIslemeModeli.Append(egitimModeli);

            // 5) Kaydet. (Önce kaydediyoruz: PredictionEngine kapatılınca modelin TensorFlow oturumu da
            //    kapanabildiği için test ölçümü kaydedilmiş modelin ayrı bir kopyasıyla yapılır.)
            string klasor = Path.GetDirectoryName(modelYolu);
            if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
            ilerleme?.Report("Model kaydediliyor...");
            _ml.Model.Save(model, tumVeri.Schema, modelYolu);

            // 6) Test verisiyle doğruluğu ölç (modelin hiç görmediği %20'lik kısım)
            ilerleme?.Report("Test görselleriyle doğruluk ölçülüyor...");
            var testGorselleri = _ml.Data.CreateEnumerable<GoruntuGirdisi>(bolme.TestSet, reuseRowObject: false).ToList();
            int dogru = 0;
            var testML = new MLContext(seed: 1);
            ITransformer kayitliModel = testML.Model.Load(modelYolu, out _);
            var motor = testML.Model.CreatePredictionEngine<GoruntuGirdisi, GoruntuCiktisi>(kayitliModel);
            foreach (var t in testGorselleri)
            {
                var tahmin = motor.Predict(new GoruntuGirdisi { GorselYolu = t.GorselYolu, Etiket = string.Empty });
                if (tahmin.TahminEdilenEtiket == t.Etiket) dogru++;
            }
            KlasoruSil(egitimKlasoru);
            sure.Stop();

            var sonuc = new EgitimSonucu(
                modelYolu, veriSeti.Kategoriler.Count, girdiler.Count, testGorselleri.Count,
                testGorselleri.Count == 0 ? 0 : (double)dogru / testGorselleri.Count, sure.Elapsed);
            ilerleme?.Report(sonuc.ToString());
            return sonuc;
        }

        /// <summary>
        /// Önceden eğitilmiş ağ dosyasını (.meta) ML.NET'in aradığı klasöre indirir.
        /// ML.NET kendisi de indirebiliyor, fakat arka plan iş parçacığından çağrıldığında
        /// indirme kilidi (Mutex) hata verdiği için dosyayı burada kendimiz indiriyoruz.
        /// Dosya bir kez indirildikten sonra tekrar indirilmez.
        /// </summary>
        private void AgDosyasiniHazirla(IProgress<string> ilerleme)
        {
            string dosyaAdi = AgDosyaAdi(Mimari);
            string klasor = Path.Combine(_ml.TempFilePath, "MLNET");
            string hedef = Path.Combine(klasor, dosyaAdi);
            if (File.Exists(hedef) && new FileInfo(hedef).Length > 0)
                return;

            Directory.CreateDirectory(klasor);
            string adres = "https://aka.ms/mlnet-resources/meta/" + dosyaAdi;
            string gecici = hedef + ".indiriliyor";
            ilerleme?.Report("Ağ dosyası indiriliyor: " + dosyaAdi);
            try
            {
                using (var istemci = new HttpClient { Timeout = TimeSpan.FromMinutes(15) })
                using (var yanit = istemci.GetAsync(adres, HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult())
                {
                    yanit.EnsureSuccessStatusCode();
                    long? toplam = yanit.Content.Headers.ContentLength;
                    using (var kaynak = yanit.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                    using (var dosya = File.Create(gecici))
                    {
                        var tampon = new byte[81920];
                        long okunan = 0;
                        int sonYuzde = -1, n;
                        while ((n = kaynak.Read(tampon, 0, tampon.Length)) > 0)
                        {
                            dosya.Write(tampon, 0, n);
                            okunan += n;
                            if (toplam > 0)
                            {
                                int yuzde = (int)(okunan * 100 / toplam.Value);
                                if (yuzde / 10 != sonYuzde / 10)
                                {
                                    sonYuzde = yuzde;
                                    ilerleme?.Report($"İndiriliyor: %{yuzde} ({okunan / (1024 * 1024)} / {toplam.Value / (1024 * 1024)} MB)");
                                }
                            }
                        }
                    }
                }
                if (File.Exists(hedef)) File.Delete(hedef);
                File.Move(gecici, hedef);
                ilerleme?.Report("Ağ dosyası indirildi.");
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException || ex is IOException)
            {
                try { if (File.Exists(gecici)) File.Delete(gecici); } catch (IOException) { }
                throw new InvalidOperationException(
                    "Ağ dosyası indirilemedi. İnternet bağlantınızı kontrol edin.\n" + adres + "\n" + ex.Message, ex);
            }
        }

        private static string AgDosyaAdi(ImageClassificationTrainer.Architecture mimari)
        {
            switch (mimari)
            {
                case ImageClassificationTrainer.Architecture.ResnetV2101: return "resnet_v2_101_299.meta";
                case ImageClassificationTrainer.Architecture.InceptionV3: return "inception_v3.meta";
                case ImageClassificationTrainer.Architecture.MobilenetV2: return "mobilenet_v2.meta";
                default: return "resnet_v2_50_299.meta";
            }
        }

        private static string MetrigiYaziyaCevir(ImageClassificationTrainer.ImageClassificationMetrics m)
        {
            if (m.Bottleneck != null)
                return $"Görseller işleniyor ({m.Bottleneck.DatasetUsed}): {m.Bottleneck.Index + 1}. görsel";
            if (m.Train != null)
                return $"Epoch {m.Train.Epoch,3} | {(m.Train.DatasetUsed == ImageClassificationTrainer.ImageClassificationMetrics.Dataset.Train ? "Eğitim" : "Test  ")} doğruluğu: %{m.Train.Accuracy * 100:0.0}";
            return m.ToString();
        }

        private static void KlasoruSil(string klasor)
        {
            try
            {
                if (Directory.Exists(klasor)) Directory.Delete(klasor, true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    /// <summary>Bir eğitimin özet bilgisi.</summary>
    public class EgitimSonucu
    {
        public EgitimSonucu(string modelYolu, int kategoriSayisi, int gorselSayisi, int testGorselSayisi, double testDogrulugu, TimeSpan sure)
        {
            ModelYolu = modelYolu;
            KategoriSayisi = kategoriSayisi;
            GorselSayisi = gorselSayisi;
            TestGorselSayisi = testGorselSayisi;
            TestDogrulugu = testDogrulugu;
            Sure = sure;
        }

        public string ModelYolu { get; }
        public int KategoriSayisi { get; }
        public int GorselSayisi { get; }
        public int TestGorselSayisi { get; }
        public double TestDogrulugu { get; }
        public TimeSpan Sure { get; }

        public override string ToString()
        {
            return $"Eğitim tamamlandı: {KategoriSayisi} kategori, {GorselSayisi} görsel, " +
                   $"test doğruluğu %{TestDogrulugu * 100:0.0} ({TestGorselSayisi} test görseli), süre {Sure:mm\\:ss}";
        }
    }
}

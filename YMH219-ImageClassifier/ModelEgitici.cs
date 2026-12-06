using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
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
            Directory.CreateDirectory(_ml.TempFilePath);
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

            // 5) Test verisiyle doğruluğu ölç
            var testGorselleri = _ml.Data.CreateEnumerable<GoruntuGirdisi>(bolme.TestSet, reuseRowObject: false).ToList();
            int dogru = 0;
            using (var motor = _ml.Model.CreatePredictionEngine<GoruntuGirdisi, GoruntuCiktisi>(model))
            {
                foreach (var t in testGorselleri)
                {
                    var tahmin = motor.Predict(new GoruntuGirdisi { GorselYolu = t.GorselYolu, Etiket = string.Empty });
                    if (tahmin.TahminEdilenEtiket == t.Etiket) dogru++;
                }
            }

            // 6) Kaydet
            string klasor = Path.GetDirectoryName(modelYolu);
            if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
            _ml.Model.Save(model, tumVeri.Schema, modelYolu);
            KlasoruSil(egitimKlasoru);
            sure.Stop();

            var sonuc = new EgitimSonucu(
                modelYolu, veriSeti.Kategoriler.Count, girdiler.Count, testGorselleri.Count,
                testGorselleri.Count == 0 ? 0 : (double)dogru / testGorselleri.Count, sure.Elapsed);
            ilerleme?.Report(sonuc.ToString());
            return sonuc;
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

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Eğitilmiş modeli (.zip) yükler ve görseller için tahmin yapar (modelin "tüketilmesi").
    /// </summary>
    public class GoruntuSiniflandirici : IDisposable
    {
        private readonly MLContext _ml = new MLContext();
        private readonly GorselHazirlayici _hazirlayici;
        private readonly object _kilit = new object();   // PredictionEngine aynı anda tek iş yapabilir
        private PredictionEngine<GoruntuGirdisi, GoruntuCiktisi> _motor;
        private string[] _kategoriler = new string[0];

        public GoruntuSiniflandirici(string geciciKlasor)
        {
            _hazirlayici = new GorselHazirlayici(geciciKlasor);
        }

        public bool ModelYuklu => _motor != null;

        public string ModelYolu { get; private set; }

        /// <summary>Modelin tanıdığı kategoriler (skor dizisiyle aynı sırada).</summary>
        public IReadOnlyList<string> Kategoriler => _kategoriler;

        /// <summary>
        /// .zip model dosyasını yükler.
        /// </summary>
        /// <exception cref="FileNotFoundException">Dosya yoksa.</exception>
        /// <exception cref="InvalidDataException">Dosya geçerli bir ML.NET görüntü modeli değilse.</exception>
        public void ModeliYukle(string modelYolu)
        {
            if (string.IsNullOrWhiteSpace(modelYolu) || !File.Exists(modelYolu))
                throw new FileNotFoundException("Model dosyası bulunamadı. Önce 'Modeli Eğit' ile model oluşturun.", modelYolu);

            ITransformer model;
            try
            {
                model = _ml.Model.Load(modelYolu, out _);
            }
            catch (Exception ex) when (!(ex is OutOfMemoryException))
            {
                throw new InvalidDataException("Model dosyası okunamadı, bozuk ya da ML.NET modeli değil: " + Path.GetFileName(modelYolu), ex);
            }

            PredictionEngine<GoruntuGirdisi, GoruntuCiktisi> motor;
            string[] kategoriler;
            try
            {
                motor = _ml.Model.CreatePredictionEngine<GoruntuGirdisi, GoruntuCiktisi>(model);
                kategoriler = KategorileriOku(motor.OutputSchema);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                // Başka bir ödevin modeli gibi, sütunları uymayan bir .zip seçildiğinde
                throw new InvalidDataException("Bu dosya bu uygulamanın görüntü sınıflandırma modeli değil (sütunlar uyuşmuyor).", ex);
            }

            lock (_kilit)
            {
                _motor?.Dispose();
                _motor = motor;
                _kategoriler = kategoriler;
                ModelYolu = modelYolu;
            }
        }

        /// <summary>
        /// Skor dizisindeki her sıranın hangi kategoriye ait olduğunu modelin şemasından okur.
        /// Eğitimde "EtiketAnahtari" sütunu kategori adlarını sırasıyla saklar.
        /// </summary>
        private static string[] KategorileriOku(DataViewSchema sema)
        {
            VBuffer<ReadOnlyMemory<char>> adlar = default;
            var sutun = sema.GetColumnOrNull("EtiketAnahtari");
            if (sutun.HasValue && sutun.Value.HasKeyValues())
                sutun.Value.GetKeyValues(ref adlar);
            else if (sema["Score"].HasSlotNames())
                sema["Score"].GetSlotNames(ref adlar);
            else
                throw new InvalidOperationException("Modelde kategori adları bulunamadı.");

            return adlar.DenseValues().Select(a => a.ToString()).ToArray();
        }

        /// <summary>
        /// Tek bir görsel için tahmin yapar.
        /// </summary>
        /// <exception cref="InvalidOperationException">Model yüklenmemişse.</exception>
        /// <exception cref="FileNotFoundException">Görsel yoksa.</exception>
        /// <exception cref="InvalidDataException">Görsel okunamıyorsa.</exception>
        public TahminSonucu Tahmin(string gorselYolu)
        {
            if (!ModelYuklu)
                throw new InvalidOperationException("Model yüklü değil. Önce modeli eğitin veya bir model dosyası yükleyin.");

            string hazirYol = _hazirlayici.Hazirla(gorselYolu);

            GoruntuCiktisi cikti;
            string[] kategoriler;
            lock (_kilit)
            {
                try
                {
                    cikti = _motor.Predict(new GoruntuGirdisi { GorselYolu = hazirYol, Etiket = string.Empty });
                }
                catch (Exception ex) when (!(ex is OutOfMemoryException))
                {
                    throw new InvalidDataException("Görsel model tarafından işlenemedi: " + Path.GetFileName(gorselYolu), ex);
                }
                kategoriler = _kategoriler;
            }

            var skorlar = new List<KategoriSkoru>();
            for (int i = 0; i < cikti.Skorlar.Length; i++)
            {
                string ad = i < kategoriler.Length ? kategoriler[i] : "Kategori " + (i + 1);
                skorlar.Add(new KategoriSkoru(ad, cikti.Skorlar[i]));
            }
            return new TahminSonucu(gorselYolu, skorlar);
        }

        /// <summary>
        /// Bir klasördeki tüm desteklenen görselleri sırayla tahmin eder.
        /// Okunamayan dosyalar atlanır ve hatalar listesine eklenir.
        /// </summary>
        public List<TahminSonucu> KlasoruTahminEt(string klasor, List<string> hatalar, IProgress<int> ilerleme = null)
        {
            if (!Directory.Exists(klasor))
                throw new DirectoryNotFoundException("Klasör bulunamadı: " + klasor);

            var dosyalar = Directory.GetFiles(klasor).Where(GorselHazirlayici.DesteklenenUzantiMi).OrderBy(f => f).ToList();
            var sonuclar = new List<TahminSonucu>();
            for (int i = 0; i < dosyalar.Count; i++)
            {
                try
                {
                    sonuclar.Add(Tahmin(dosyalar[i]));
                }
                catch (Exception ex) when (ex is InvalidDataException || ex is FileNotFoundException)
                {
                    hatalar?.Add(Path.GetFileName(dosyalar[i]) + ": " + ex.Message);
                }
                ilerleme?.Report((i + 1) * 100 / dosyalar.Count);
            }
            return sonuclar;
        }

        public void Dispose()
        {
            _motor?.Dispose();
            _motor = null;
            _hazirlayici.Temizle();
        }
    }
}

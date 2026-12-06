using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Görsel dosyalarını modele verilmeden önce kontrol eder.
    /// ML.NET'in görüntü sınıflandırıcısı içeride TensorFlow'un JPEG çözücüsünü kullandığı için
    /// PNG/BMP gibi diğer formatlar geçici bir JPEG kopyasına dönüştürülür.
    /// </summary>
    public class GorselHazirlayici
    {
        public static readonly string[] DesteklenenUzantilar = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        private readonly string _geciciKlasor;

        public GorselHazirlayici(string geciciKlasor)
        {
            _geciciKlasor = geciciKlasor;
        }

        public static bool DesteklenenUzantiMi(string yol)
        {
            string uzanti = Path.GetExtension(yol).ToLowerInvariant();
            return DesteklenenUzantilar.Contains(uzanti);
        }

        /// <summary>
        /// Dosyanın var olduğunu ve okunabilir bir görsel olduğunu kontrol eder.
        /// Modelin okuyabileceği (JPEG) bir dosyanın yolunu döndürür.
        /// </summary>
        /// <exception cref="FileNotFoundException">Dosya yoksa.</exception>
        /// <exception cref="InvalidDataException">Dosya desteklenmiyorsa veya bozuksa.</exception>
        public string Hazirla(string yol)
        {
            if (string.IsNullOrWhiteSpace(yol) || !File.Exists(yol))
                throw new FileNotFoundException("Görsel dosyası bulunamadı.", yol);

            if (!DesteklenenUzantiMi(yol))
                throw new InvalidDataException(
                    $"Desteklenmeyen dosya türü: {Path.GetExtension(yol)}. Desteklenenler: {string.Join(", ", DesteklenenUzantilar)}");

            if (JpegMi(yol))
                return yol;

            // JPEG değilse (PNG, BMP...) GDI+ ile açıp geçici JPEG olarak kaydediyoruz.
            try
            {
                Directory.CreateDirectory(_geciciKlasor);
                string hedef = Path.Combine(_geciciKlasor, Guid.NewGuid().ToString("N") + ".jpg");
                using (var resim = Image.FromFile(yol))
                using (var bmp = new Bitmap(resim))   // saydam PNG'ler için arka planı sabitler
                {
                    bmp.Save(hedef, ImageFormat.Jpeg);
                }
                return hedef;
            }
            catch (Exception ex) when (ex is OutOfMemoryException || ex is ArgumentException || ex is ExternalException)
            {
                // GDI+ bozuk görsellerde OutOfMemoryException fırlatır
                throw new InvalidDataException("Dosya geçerli bir görsel değil veya bozuk: " + Path.GetFileName(yol), ex);
            }
        }

        /// <summary>Dosyanın ilk iki baytına bakar: JPEG dosyaları FF D8 ile başlar.</summary>
        private static bool JpegMi(string yol)
        {
            using (var fs = File.OpenRead(yol))
            {
                return fs.ReadByte() == 0xFF && fs.ReadByte() == 0xD8;
            }
        }

        /// <summary>Oluşturulan geçici dosyaları siler.</summary>
        public void Temizle()
        {
            try
            {
                if (Directory.Exists(_geciciKlasor))
                    Directory.Delete(_geciciKlasor, true);
            }
            catch (IOException) { /* kullanımdaysa bir sonraki açılışta silinir */ }
            catch (UnauthorizedAccessException) { }
        }
    }
}

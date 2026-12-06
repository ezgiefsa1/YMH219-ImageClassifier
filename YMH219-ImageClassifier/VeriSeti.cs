using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Etiketli görüntü veri seti. Klasör yapısından okunur:
    /// <code>
    /// VeriSeti\
    ///   papatya\  *.jpg
    ///   aycicegi\ *.jpg
    ///   gul\      *.jpg
    /// </code>
    /// Her alt klasörün adı bir kategori (etiket) kabul edilir.
    /// </summary>
    public class VeriSeti
    {
        public const int KategoriBasinaEnAzGorsel = 5;

        private VeriSeti(string klasor, List<GoruntuGirdisi> gorseller)
        {
            Klasor = klasor;
            Gorseller = gorseller;
        }

        public string Klasor { get; }

        public IReadOnlyList<GoruntuGirdisi> Gorseller { get; }

        public IReadOnlyList<string> Kategoriler =>
            Gorseller.Select(g => g.Etiket).Distinct().OrderBy(k => k).ToList();

        /// <summary>Her kategoride kaç görsel olduğu (ör. papatya: 40).</summary>
        public Dictionary<string, int> KategoriSayilari() =>
            Gorseller.GroupBy(g => g.Etiket).OrderBy(g => g.Key).ToDictionary(g => g.Key, g => g.Count());

        /// <summary>
        /// Klasördeki görselleri okur ve veri setinin eğitime uygun olup olmadığını kontrol eder.
        /// </summary>
        /// <exception cref="DirectoryNotFoundException">Klasör yoksa.</exception>
        /// <exception cref="InvalidDataException">En az 2 kategori yoksa veya bir kategoride yeterli görsel yoksa.</exception>
        public static VeriSeti KlasordenYukle(string klasor)
        {
            if (string.IsNullOrWhiteSpace(klasor) || !Directory.Exists(klasor))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı: " + klasor);

            var gorseller = new List<GoruntuGirdisi>();
            foreach (string kategoriKlasoru in Directory.GetDirectories(klasor).OrderBy(d => d))
            {
                string kategori = Path.GetFileName(kategoriKlasoru);
                var dosyalar = Directory.GetFiles(kategoriKlasoru)
                    .Where(GorselHazirlayici.DesteklenenUzantiMi)
                    .OrderBy(f => f);

                foreach (string dosya in dosyalar)
                    gorseller.Add(new GoruntuGirdisi { GorselYolu = dosya, Etiket = kategori });
            }

            var veriSeti = new VeriSeti(klasor, gorseller);
            veriSeti.Dogrula();
            return veriSeti;
        }

        private void Dogrula()
        {
            var sayilar = KategoriSayilari();
            if (sayilar.Count < 2)
                throw new InvalidDataException(
                    "Veri setinde en az 2 kategori (görsel içeren 2 alt klasör) olmalıdır. Bulunan: " + sayilar.Count);

            var eksikler = sayilar.Where(s => s.Value < KategoriBasinaEnAzGorsel).Select(s => $"{s.Key} ({s.Value})").ToList();
            if (eksikler.Count > 0)
                throw new InvalidDataException(
                    $"Her kategoride en az {KategoriBasinaEnAzGorsel} görsel olmalıdır. Yetersiz kategoriler: {string.Join(", ", eksikler)}");
        }

        public override string ToString()
        {
            return string.Join(", ", KategoriSayilari().Select(s => $"{s.Key}: {s.Value}")) +
                   $" (toplam {Gorseller.Count} görsel)";
        }
    }
}

using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Tahmin sonuçlarını Excel'de açılabilen bir CSV dosyasına kaydeder.
    /// </summary>
    public static class SonucKaydedici
    {
        public static void CsvKaydet(string dosyaYolu, IEnumerable<TahminSonucu> sonuclar)
        {
            var liste = sonuclar.ToList();
            var kategoriler = liste.SelectMany(s => s.TumSkorlar.Select(k => k.Kategori)).Distinct().OrderBy(k => k).ToList();

            // Türkçe Excel ';' ayırıcıyı ve ',' ondalığı bekler; UTF-8 BOM ile Türkçe harfler bozulmaz.
            var kultur = CultureInfo.GetCultureInfo("tr-TR");
            using (var yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true)))
            {
                yazici.WriteLine("Dosya;Tahmin;Güven (%);" + string.Join(";", kategoriler.Select(k => k + " (%)")));
                foreach (var s in liste)
                {
                    var satir = new List<string>
                    {
                        Temizle(Path.GetFileName(s.GorselYolu)),
                        Temizle(s.Etiket),
                        (s.Guven * 100).ToString("0.00", kultur)
                    };
                    foreach (string k in kategoriler)
                    {
                        var skor = s.TumSkorlar.FirstOrDefault(x => x.Kategori == k);
                        satir.Add(skor == null ? "" : (skor.Olasilik * 100).ToString("0.00", kultur));
                    }
                    yazici.WriteLine(string.Join(";", satir));
                }
            }
        }

        private static string Temizle(string deger)
        {
            return (deger ?? "").Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
        }
    }
}

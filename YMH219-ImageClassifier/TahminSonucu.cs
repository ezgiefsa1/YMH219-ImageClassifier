using System;
using System.Collections.Generic;
using System.Linq;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Tek bir görsel için yapılan tahminin, arayüzde gösterilmeye hazır hali.
    /// </summary>
    public class TahminSonucu
    {
        public TahminSonucu(string gorselYolu, IEnumerable<KategoriSkoru> skorlar)
        {
            GorselYolu = gorselYolu;
            // En olası kategori en üstte olsun
            TumSkorlar = skorlar.OrderByDescending(s => s.Olasilik).ToList();
            if (TumSkorlar.Count == 0)
                throw new ArgumentException("Model hiç skor döndürmedi.");
        }

        public string GorselYolu { get; }

        /// <summary>Tüm kategorilerin olasılıkları, büyükten küçüğe sıralı.</summary>
        public IReadOnlyList<KategoriSkoru> TumSkorlar { get; }

        public string Etiket => TumSkorlar[0].Kategori;

        /// <summary>Tahmin edilen kategorinin olasılığı (0-1).</summary>
        public float Guven => TumSkorlar[0].Olasilik;

        public int GuvenYuzdesi => (int)Math.Round(Guven * 100);

        public override string ToString()
        {
            return $"{Etiket} (%{GuvenYuzdesi})";
        }
    }

    /// <summary>Bir kategori ve modelin o kategoriye verdiği olasılık.</summary>
    public class KategoriSkoru
    {
        public KategoriSkoru(string kategori, float olasilik)
        {
            Kategori = kategori;
            Olasilik = olasilik;
        }

        public string Kategori { get; }
        public float Olasilik { get; }
    }
}

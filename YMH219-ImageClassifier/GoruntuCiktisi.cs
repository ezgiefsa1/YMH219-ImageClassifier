using Microsoft.ML.Data;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Modelin tahmin çıktısı. ML.NET sütun adlarını özelliklere ColumnName ile bağlarız.
    /// </summary>
    public class GoruntuCiktisi
    {
        /// <summary>Modelin en yüksek olasılık verdiği kategori.</summary>
        [ColumnName("PredictedLabel")]
        public string TahminEdilenEtiket { get; set; }

        /// <summary>Her kategori için olasılık (0-1). Sırası modeldeki kategori sırasıdır.</summary>
        [ColumnName("Score")]
        public float[] Skorlar { get; set; }
    }
}

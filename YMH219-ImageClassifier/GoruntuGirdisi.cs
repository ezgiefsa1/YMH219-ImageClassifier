namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Modele verilen tek satırlık veri: görselin dosya yolu ve (eğitimde) kategorisi.
    /// Görselin kendisi pipeline içinde LoadRawImageBytes ile bu yoldan okunur.
    /// </summary>
    public class GoruntuGirdisi
    {
        public string GorselYolu { get; set; }

        /// <summary>Eğitimde klasör adı (ör. "papatya"). Tahminde boş bırakılır.</summary>
        public string Etiket { get; set; }
    }
}

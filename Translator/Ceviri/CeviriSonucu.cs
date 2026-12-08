using System.Text.Json.Serialization;

namespace Translator.Ceviri
{
    /// <summary>
    /// Tamamlanmış bir çeviri. Hem arayüzde gösterilir hem de çeviri geçmişinde (JSON) saklanır.
    /// Özellikler JSON'dan geri okunabilmesi için set edilebilir.
    /// </summary>
    public sealed class CeviriSonucu
    {
        public string KaynakMetin { get; set; } = "";
        public string CevrilenMetin { get; set; } = "";
        public string KaynakDilKodu { get; set; } = "";
        public string HedefDilKodu { get; set; } = "";

        /// <summary>Servisin verdiği eşleşme/kalite oranı (0 ile 1 arası).</summary>
        public double EslesmeOrani { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        [JsonIgnore]
        public string DilYonu => $"{KaynakDilKodu} → {HedefDilKodu}";

        [JsonIgnore]
        public Dil? KaynakDil => Dil.KodaGore(KaynakDilKodu);

        [JsonIgnore]
        public Dil? HedefDil => Dil.KodaGore(HedefDilKodu);
    }
}

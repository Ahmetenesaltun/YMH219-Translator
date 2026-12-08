namespace Translator.Ceviri
{
    /// <summary>
    /// Çeviri yapılabilecek bir dil: servise gönderilen kod (ör. "tr") ve arayüzde görünen ad (ör. "Türkçe").
    /// Hazır dil listesi de bu sınıfta tutulur.
    /// </summary>
    public sealed class Dil
    {
        public string Kod { get; }
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            if (string.IsNullOrWhiteSpace(kod))
                throw new ArgumentException("Dil kodu boş olamaz.", nameof(kod));
            Kod = kod;
            Ad = ad;
        }

        /// <summary>ComboBox ve listelerde görünen metin.</summary>
        public override string ToString() => Ad;

        /// <summary>Uygulamadaki hazır dil listesi (MyMemory'nin desteklediği ISO dil kodları).</summary>
        public static IReadOnlyList<Dil> Desteklenenler { get; } = new List<Dil>
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("pt", "Portekizce"),
            new Dil("nl", "Felemenkçe"),
            new Dil("ru", "Rusça"),
            new Dil("ar", "Arapça"),
            new Dil("az", "Azerbaycan Türkçesi"),
            new Dil("el", "Yunanca"),
            new Dil("ja", "Japonca"),
            new Dil("ko", "Korece"),
            new Dil("zh-CN", "Çince (Basitleştirilmiş)")
        };

        /// <summary>Koda göre hazır listedeki dili bulur; yoksa null döner.</summary>
        public static Dil? KodaGore(string? kod)
        {
            return Desteklenenler.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
        }
    }
}

namespace Translator.Ceviri
{
    /// <summary>Çeviri işleminin neden başarısız olduğunu belirtir; arayüz mesaj başlığını buna göre seçer.</summary>
    public enum HataTuru
    {
        GecersizGirdi,   // boş metin, aynı dil, çok uzun metin
        BaglantiYok,     // internet yok / sunucuya ulaşılamadı
        ZamanAsimi,      // servis belirlenen sürede cevap vermedi
        KotaDoldu,       // ücretsiz günlük kota bitti
        ServisHatasi,    // servis hata kodu döndürdü
        GecersizCevap    // JSON beklenen biçimde değil
    }

    /// <summary>
    /// Çeviri servisinin fırlattığı tek istisna türü. Form, ağ/JSON ayrıntılarını bilmeden
    /// yalnızca bu istisnayı yakalayıp kullanıcıya anlaşılır bir mesaj gösterir.
    /// </summary>
    public sealed class CeviriHatasi : Exception
    {
        public HataTuru Tur { get; }

        public CeviriHatasi(HataTuru tur, string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
            Tur = tur;
        }
    }
}

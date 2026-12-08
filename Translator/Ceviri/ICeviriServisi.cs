namespace Translator.Ceviri
{
    /// <summary>
    /// Çeviri servislerinin ortak sözleşmesi. Form bu arayüze göre yazıldığı için
    /// başka bir API'ye (ör. anahtar gerektiren bir servise) geçmek yalnızca yeni bir sınıf yazmayı gerektirir.
    /// </summary>
    public interface ICeviriServisi
    {
        /// <summary>Arayüzde gösterilecek servis adı.</summary>
        string Ad { get; }

        /// <summary>Metni kaynak dilden hedef dile asenkron olarak çevirir.</summary>
        /// <exception cref="CeviriHatasi">Girdi geçersizse veya ağ/servis hatası olursa.</exception>
        /// <exception cref="OperationCanceledException">Kullanıcı isteği iptal ederse.</exception>
        Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default);
    }
}

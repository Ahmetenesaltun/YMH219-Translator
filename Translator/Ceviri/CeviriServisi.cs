using System.Net;
using System.Text;
using System.Text.Json;

namespace Translator.Ceviri
{
    /// <summary>
    /// MyMemory Translation API (https://mymemory.translated.net) ile çeviri yapar.
    /// Ücretsizdir ve API anahtarı gerektirmez. İstek:
    ///   GET https://api.mymemory.translated.net/get?q=METİN&amp;langpair=en|tr
    /// Cevap (kısaltılmış):
    ///   { "responseData": { "translatedText": "...", "match": 0.98 }, "responseStatus": 200, "quotaFinished": false }
    /// </summary>
    public sealed class CeviriServisi : ICeviriServisi, IDisposable
    {
        /// <summary>Ücretsiz servisin tek istekte kabul ettiği en büyük metin boyutu (UTF-8 bayt).</summary>
        public const int AzamiBayt = 500;

        private const string AdresTemeli = "https://api.mymemory.translated.net/get";
        private static readonly TimeSpan ZamanAsimiSuresi = TimeSpan.FromSeconds(15);

        // HttpClient her istekte yeniden oluşturulmaz; uygulama boyunca tek nesne kullanılır.
        private readonly HttpClient istemci;

        public string Ad => "MyMemory Translation API";

        public CeviriServisi() : this(new HttpClient())
        {
        }

        public CeviriServisi(HttpClient istemci)
        {
            this.istemci = istemci;
            this.istemci.Timeout = ZamanAsimiSuresi;
            this.istemci.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        }

        public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
        {
            GirdiyiDogrula(metin, kaynak, hedef);
            string temizMetin = metin.Trim();

            // Metin ve dil çifti adrese eklenmeden önce kodlanır (boşluk, &, Türkçe karakterler vb.).
            string adres = $"{AdresTemeli}?q={Uri.EscapeDataString(temizMetin)}" +
                           $"&langpair={Uri.EscapeDataString(kaynak.Kod + "|" + hedef.Kod)}";

            string json;
            try
            {
                // await: istek sürerken arayüz iş parçacığı serbest kalır, form donmaz.
                using HttpResponseMessage cevap = await istemci.GetAsync(adres, iptal);

                if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
                    throw new CeviriHatasi(HataTuru.KotaDoldu,
                        "Çeviri servisine çok fazla istek gönderildi veya günlük ücretsiz kota doldu. Bir süre sonra tekrar deneyin.");

                if (!cevap.IsSuccessStatusCode)
                    throw new CeviriHatasi(HataTuru.ServisHatasi,
                        $"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode} {cevap.ReasonPhrase}). Lütfen daha sonra tekrar deneyin.");

                json = await cevap.Content.ReadAsStringAsync(iptal);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                // Kullanıcı iptal etmediyse TaskCanceledException, HttpClient zaman aşımı demektir.
                throw new CeviriHatasi(HataTuru.ZamanAsimi,
                    $"Çeviri servisi {ZamanAsimiSuresi.TotalSeconds:0} saniye içinde cevap vermedi. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriHatasi(HataTuru.BaglantiYok,
                    "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin." +
                    Environment.NewLine + Environment.NewLine + "Ayrıntı: " + ex.Message, ex);
            }

            return CevabiCozumle(json, temizMetin, kaynak, hedef);
        }

        /// <summary>Servise gitmeden önce yakalanabilecek hatalar.</summary>
        private static void GirdiyiDogrula(string metin, Dil kaynak, Dil hedef)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new CeviriHatasi(HataTuru.GecersizGirdi, "Lütfen çevrilecek bir metin girin.");

            if (kaynak is null || hedef is null)
                throw new CeviriHatasi(HataTuru.GecersizGirdi, "Lütfen kaynak ve hedef dili seçin.");

            if (kaynak.Kod == hedef.Kod)
                throw new CeviriHatasi(HataTuru.GecersizGirdi, "Kaynak ve hedef dil aynı olamaz. Farklı bir hedef dil seçin.");

            int bayt = BaytSayisi(metin);
            if (bayt > AzamiBayt)
                throw new CeviriHatasi(HataTuru.GecersizGirdi,
                    $"Metin çok uzun ({bayt} bayt). Ücretsiz servis tek seferde en fazla {AzamiBayt} bayt (UTF-8) çevirebilir; " +
                    "metni kısaltın veya parça parça çevirin.");
        }

        /// <summary>Metnin servise gönderilecek UTF-8 boyutu (Türkçe karakterler 2 bayt sayılır).</summary>
        public static int BaytSayisi(string metin) => Encoding.UTF8.GetByteCount(metin.Trim());

        /// <summary>Servisten gelen JSON cevabını System.Text.Json ile çözümler.</summary>
        internal static CeviriSonucu CevabiCozumle(string json, string metin, Dil kaynak, Dil hedef)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement kok = belge.RootElement;

                if (kok.TryGetProperty("quotaFinished", out JsonElement kota) && kota.ValueKind == JsonValueKind.True)
                    throw new CeviriHatasi(HataTuru.KotaDoldu, "Günlük ücretsiz çeviri kotası doldu. Lütfen daha sonra tekrar deneyin.");

                int durum = DurumKodu(kok);
                if (durum != 200)
                {
                    string ayrinti = kok.TryGetProperty("responseDetails", out JsonElement d) && d.ValueKind == JsonValueKind.String
                        ? d.GetString() ?? ""
                        : "";
                    throw new CeviriHatasi(durum == 429 ? HataTuru.KotaDoldu : HataTuru.ServisHatasi,
                        $"Çeviri servisi isteği kabul etmedi (kod {durum}). {ayrinti}".Trim());
                }

                JsonElement veri = kok.GetProperty("responseData");
                string ceviri = veri.GetProperty("translatedText").GetString() ?? "";

                if (string.IsNullOrWhiteSpace(ceviri))
                    throw new CeviriHatasi(HataTuru.GecersizCevap, "Çeviri servisi boş bir çeviri döndürdü.");

                // Kota bittiğinde servis bazen uyarıyı çeviri metni olarak gönderir.
                if (ceviri.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                    throw new CeviriHatasi(HataTuru.KotaDoldu, "Günlük ücretsiz çeviri kotası doldu. Lütfen daha sonra tekrar deneyin.");

                double oran = 0;
                if (veri.TryGetProperty("match", out JsonElement eslesme) && eslesme.ValueKind == JsonValueKind.Number)
                    oran = eslesme.GetDouble();

                return new CeviriSonucu
                {
                    KaynakMetin = metin,
                    CevrilenMetin = WebUtility.HtmlDecode(ceviri),   // ör. "&#39;" -> "'"
                    KaynakDilKodu = kaynak.Kod,
                    HedefDilKodu = hedef.Kod,
                    EslesmeOrani = oran,
                    Tarih = DateTime.Now
                };
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new CeviriHatasi(HataTuru.GecersizCevap, "Çeviri servisinden beklenmeyen biçimde bir cevap geldi.", ex);
            }
        }

        /// <summary>"responseStatus" bazen sayı (200), bazen metin ("403") olarak gelir; ikisini de okur.</summary>
        private static int DurumKodu(JsonElement kok)
        {
            if (!kok.TryGetProperty("responseStatus", out JsonElement s))
                return 200;
            if (s.ValueKind == JsonValueKind.Number && s.TryGetInt32(out int sayi))
                return sayi;
            if (s.ValueKind == JsonValueKind.String && int.TryParse(s.GetString(), out int metindenSayi))
                return metindenSayi;
            return 0;
        }

        public void Dispose() => istemci.Dispose();
    }
}

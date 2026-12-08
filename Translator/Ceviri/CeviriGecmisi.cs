using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Translator.Ceviri
{
    /// <summary>
    /// Yapılan çevirilerin listesi. Uygulama kapanıp açılınca kaybolmaması için
    /// %APPDATA%\YMH219-Translator\gecmis.json dosyasında saklanır; .txt / .csv / .json olarak dışa aktarılabilir.
    /// </summary>
    public sealed class CeviriGecmisi
    {
        public const int AzamiKayit = 200;

        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Türkçe karakterler dosyada okunur kalsın
        };

        private readonly List<CeviriSonucu> kayitlar = new List<CeviriSonucu>();

        public string DosyaYolu { get; }

        /// <summary>En yeni çeviri başta olacak şekilde kayıtlar.</summary>
        public IReadOnlyList<CeviriSonucu> Kayitlar => kayitlar;

        public CeviriGecmisi()
            : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator", "gecmis.json"))
        {
        }

        public CeviriGecmisi(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        public void Ekle(CeviriSonucu sonuc)
        {
            kayitlar.Insert(0, sonuc);
            if (kayitlar.Count > AzamiKayit)
                kayitlar.RemoveAt(kayitlar.Count - 1);
        }

        public void Temizle() => kayitlar.Clear();

        /// <summary>Kayıtlı geçmişi dosyadan okur. Dosya yoksa geçmiş boş kalır.</summary>
        /// <exception cref="InvalidDataException">Dosya bozuksa.</exception>
        public void Yukle()
        {
            if (!File.Exists(DosyaYolu))
                return;
            try
            {
                List<CeviriSonucu>? okunan = JsonSerializer.Deserialize<List<CeviriSonucu>>(File.ReadAllText(DosyaYolu), JsonAyarlari);
                kayitlar.Clear();
                if (okunan != null)
                    kayitlar.AddRange(okunan.Take(AzamiKayit));
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Çeviri geçmişi dosyası okunamadı (bozuk olabilir): " + DosyaYolu, ex);
            }
        }

        public void Kaydet()
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);
            File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(kayitlar, JsonAyarlari), Encoding.UTF8);
        }

        /// <summary>Geçmişi uzantıya göre .txt, .csv veya .json olarak verilen dosyaya yazar.</summary>
        public void DisaAktar(string yol)
        {
            string uzanti = Path.GetExtension(yol).ToLowerInvariant();
            string icerik = uzanti switch
            {
                ".csv" => CsvOlustur(),
                ".json" => JsonSerializer.Serialize(kayitlar, JsonAyarlari),
                _ => MetinOlustur()
            };
            // UTF-8 BOM: Excel'in .csv dosyasındaki Türkçe karakterleri doğru göstermesi için
            File.WriteAllText(yol, icerik, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private string MetinOlustur()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("YMH219-Translator — Çeviri Geçmişi");
            sb.AppendLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}   Kayıt sayısı: {kayitlar.Count}");
            sb.AppendLine(new string('=', 60));
            foreach (CeviriSonucu k in kayitlar)
            {
                sb.AppendLine($"[{k.Tarih:dd.MM.yyyy HH:mm:ss}] {DilAdi(k.KaynakDilKodu)} → {DilAdi(k.HedefDilKodu)}");
                sb.AppendLine("  Metin : " + k.KaynakMetin);
                sb.AppendLine("  Çeviri: " + k.CevrilenMetin);
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private string CsvOlustur()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Tarih;KaynakDil;HedefDil;Metin;Ceviri;EslesmeOrani");
            foreach (CeviriSonucu k in kayitlar)
            {
                sb.AppendLine(string.Join(";",
                    k.Tarih.ToString("yyyy-MM-dd HH:mm:ss"),
                    k.KaynakDilKodu,
                    k.HedefDilKodu,
                    CsvAlani(k.KaynakMetin),
                    CsvAlani(k.CevrilenMetin),
                    k.EslesmeOrani.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));
            }
            return sb.ToString();
        }

        /// <summary>Ayraç, tırnak veya satır sonu içeren alanları tırnak içine alır.</summary>
        private static string CsvAlani(string deger)
        {
            if (deger.IndexOfAny(new[] { ';', '"', '\n', '\r' }) < 0)
                return deger;
            return "\"" + deger.Replace("\"", "\"\"") + "\"";
        }

        private static string DilAdi(string kod) => Dil.KodaGore(kod)?.Ad ?? kod;
    }
}

using System.Text.Json;

namespace Translator.Ceviri
{
    /// <summary>
    /// Son seçilen kaynak ve hedef dili %APPDATA%\YMH219-Translator\dil-tercihi.json dosyasında saklar;
    /// uygulama yeniden açılınca aynı dillerle başlar.
    /// </summary>
    public sealed class DilTercihi
    {
        public string KaynakDilKodu { get; set; } = "en";
        public string HedefDilKodu { get; set; } = "tr";

        private static readonly string DosyaYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator", "dil-tercihi.json");

        /// <summary>Kayıtlı tercihi okur; dosya yoksa veya bozuksa varsayılan (İngilizce → Türkçe) döner.</summary>
        public static DilTercihi Yukle()
        {
            try
            {
                if (File.Exists(DosyaYolu))
                    return JsonSerializer.Deserialize<DilTercihi>(File.ReadAllText(DosyaYolu)) ?? new DilTercihi();
            }
            catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
            {
                // Tercih dosyası okunamazsa varsayılan dillerle devam edilir.
            }
            return new DilTercihi();
        }

        public void Kaydet()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
                File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(this));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Tercih kaydedilemezse uygulamanın çalışması etkilenmez.
            }
        }
    }
}

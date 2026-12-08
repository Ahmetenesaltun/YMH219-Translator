using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace Translator.Ceviri
{
    /// <summary>
    /// Çevrilen metni Windows'un konuşma sentezi (Windows.Media.SpeechSynthesis) ile sesli okur.
    /// Hedef dile uygun, bilgisayarda yüklü bir ses seçilir (ör. Türkçe için "Microsoft Tolga").
    /// </summary>
    public sealed class SesliOkuyucu : IDisposable
    {
        private readonly MediaPlayer oynatici = new MediaPlayer();

        /// <summary>Bu dil için bilgisayarda yüklü bir ses var mı?</summary>
        public bool SesVarMi(Dil dil) => SesBul(dil) != null;

        public async Task OkuAsync(string metin, Dil dil)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new InvalidOperationException("Okunacak bir çeviri yok. Önce bir metin çevirin.");

            VoiceInformation ses = SesBul(dil) ?? throw new InvalidOperationException(
                $"Bilgisayarda {dil.Ad} için yüklü bir konuşma sesi bulunamadı.{Environment.NewLine}" +
                "Windows Ayarlar > Zaman ve dil > Konuşma bölümünden bu dil için ses ekleyebilirsiniz.");

            Durdur();
            using SpeechSynthesizer sentezleyici = new SpeechSynthesizer { Voice = ses };
            SpeechSynthesisStream akis = await sentezleyici.SynthesizeTextToStreamAsync(metin);
            oynatici.Source = MediaSource.CreateFromStream(akis, akis.ContentType);
            oynatici.Play();
        }

        public void Durdur()
        {
            oynatici.Pause();
            oynatici.Source = null;
        }

        /// <summary>Dil koduna ("tr", "zh-CN" ...) uyan ilk yüklü sesi bulur.</summary>
        private static VoiceInformation? SesBul(Dil dil)
        {
            string anaKod = dil.Kod.Split('-')[0];
            try
            {
                return SpeechSynthesizer.AllVoices.FirstOrDefault(v =>
                           v.Language.Equals(dil.Kod, StringComparison.OrdinalIgnoreCase))
                       ?? SpeechSynthesizer.AllVoices.FirstOrDefault(v =>
                           v.Language.StartsWith(anaKod + "-", StringComparison.OrdinalIgnoreCase) ||
                           v.Language.Equals(anaKod, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception)
            {
                return null;   // konuşma bileşeni olmayan Windows sürümleri
            }
        }

        public void Dispose() => oynatici.Dispose();
    }
}

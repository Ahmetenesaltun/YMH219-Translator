using Translator.Ceviri;

namespace Translator
{
    /// <summary>
    /// Ana pencere. Çeviri, geçmiş ve sesli okuma işlerini kendisi yapmaz;
    /// ICeviriServisi, CeviriGecmisi ve SesliOkuyucu sınıflarına devreder.
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly ICeviriServisi servis;
        private readonly CeviriGecmisi gecmis = new CeviriGecmisi();
        private readonly SesliOkuyucu okuyucu = new SesliOkuyucu();
        private CancellationTokenSource? iptalKaynagi;

        public AnaForm()
        {
            InitializeComponent();
            servis = new CeviriServisi();

            object[] diller = Dil.Desteklenenler.Cast<object>().ToArray();
            cmbKaynak.Items.AddRange(diller);
            cmbHedef.Items.AddRange(diller);
            // Son kullanılan diller hatırlanır (ilk açılışta İngilizce → Türkçe)
            DilTercihi tercih = DilTercihi.Yukle();
            cmbKaynak.SelectedItem = Dil.KodaGore(tercih.KaynakDilKodu) ?? Dil.KodaGore("en");
            cmbHedef.SelectedItem = Dil.KodaGore(tercih.HedefDilKodu) ?? Dil.KodaGore("tr");

            lblServis.Text = $"Servis: {servis.Ad} (anahtarsız)";
            txtKaynak.KeyDown += txtKaynak_KeyDown;
            FormClosing += AnaForm_FormClosing;

            GecmisiYukle();
            BaytSayaciniGuncelle();
            IslemDurumu(false);
            DurumYaz("Hazır. Metni yazıp Çevir'e (veya Ctrl+Enter) basın.");
            ActiveControl = txtKaynak;
        }

        // ---------------- Çeviri ----------------

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            if (iptalKaynagi != null)
                return;   // önceki istek sürüyor

            if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef)
            {
                HataGoster("Lütfen kaynak ve hedef dili seçin.", "Eksik bilgi", MessageBoxIcon.Warning);
                return;
            }

            using CancellationTokenSource kaynakIptal = new CancellationTokenSource();
            iptalKaynagi = kaynakIptal;
            IslemDurumu(true);
            DurumYaz($"{kaynak.Ad} → {hedef.Ad} çevriliyor...");
            lblEslesme.Text = "";

            try
            {
                // İstek arka planda sürerken form tıklamalara cevap vermeye devam eder (İptal butonu çalışır).
                CeviriSonucu sonuc = await servis.CevirAsync(txtKaynak.Text, kaynak, hedef, kaynakIptal.Token);

                txtSonuc.Text = sonuc.CevrilenMetin;
                lblEslesme.Text = $"Eşleşme oranı: %{sonuc.EslesmeOrani * 100:0}";
                gecmis.Ekle(sonuc);
                GecmisiGoster();
                GecmisiKaydet();
                DurumYaz($"Çeviri tamamlandı: {kaynak.Ad} → {hedef.Ad}.");
            }
            catch (OperationCanceledException)
            {
                IslemDurumu(false);
                DurumYaz("Çeviri iptal edildi.");
            }
            catch (CeviriHatasi ex)
            {
                IslemDurumu(false);   // mesaj kutusu açılmadan önce arayüz normale dönsün
                DurumYaz("Çeviri yapılamadı: " + IlkSatir(ex.Message), hata: true);
                MessageBoxIcon simge = ex.Tur == HataTuru.GecersizGirdi ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
                HataGoster(ex.Message, HataBasligi(ex.Tur), simge);
            }
            catch (Exception ex)
            {
                // Beklenmeyen bir durumda bile uygulama kapanmaz.
                IslemDurumu(false);
                DurumYaz("Beklenmeyen hata: " + ex.Message, hata: true);
                HataGoster("Beklenmeyen bir hata oluştu:" + Environment.NewLine + ex.Message, "Hata", MessageBoxIcon.Error);
            }
            finally
            {
                iptalKaynagi = null;
                IslemDurumu(false);
            }
        }

        private void btnIptal_Click(object? sender, EventArgs e)
        {
            iptalKaynagi?.Cancel();
        }

        private void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // metne satır sonu eklenmesin
                btnCevir.PerformClick();
            }
            else if (e.Control && e.KeyCode == Keys.D)
            {
                e.SuppressKeyPress = true;   // Ctrl+D: kaynak ve hedef dili yer değiştir
                if (btnDegistir.Enabled)
                    btnDegistir.PerformClick();
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                e.SuppressKeyPress = true;   // çok satırlı TextBox'ta Ctrl+A varsayılan olarak çalışmaz
                txtKaynak.SelectAll();
            }
        }

        private void txtKaynak_TextChanged(object? sender, EventArgs e)
        {
            BaytSayaciniGuncelle();
        }

        private void BaytSayaciniGuncelle()
        {
            int bayt = CeviriServisi.BaytSayisi(txtKaynak.Text);
            lblBayt.Text = $"{bayt} / {CeviriServisi.AzamiBayt} bayt";
            lblBayt.ForeColor = bayt > CeviriServisi.AzamiBayt ? Color.Firebrick : SystemColors.GrayText;
        }

        private void btnDegistir_Click(object? sender, EventArgs e)
        {
            object? eskiKaynak = cmbKaynak.SelectedItem;
            cmbKaynak.SelectedItem = cmbHedef.SelectedItem;
            cmbHedef.SelectedItem = eskiKaynak;

            // Çeviri varsa, onu yeni kaynak metin yap (ters yönde çeviriye hazır)
            if (txtSonuc.TextLength > 0)
            {
                txtKaynak.Text = txtSonuc.Text;
                txtSonuc.Clear();
                lblEslesme.Text = "";
            }
            DurumYaz("Diller yer değiştirdi.");
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtSonuc.Clear();
            lblEslesme.Text = "";
            txtKaynak.Focus();
            DurumYaz("Metin alanları temizlendi.");
        }

        // ---------------- Çeviri sonucu ----------------

        private void btnKopyala_Click(object? sender, EventArgs e)
        {
            if (txtSonuc.TextLength == 0)
            {
                DurumYaz("Kopyalanacak bir çeviri yok.", hata: true);
                return;
            }
            try
            {
                Clipboard.SetText(txtSonuc.Text);
                DurumYaz("Çeviri panoya kopyalandı.");
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                DurumYaz("Pano şu anda başka bir uygulama tarafından kullanılıyor; tekrar deneyin.", hata: true);
            }
        }

        private async void btnSesliOku_Click(object? sender, EventArgs e)
        {
            if (cmbHedef.SelectedItem is not Dil hedef)
                return;
            try
            {
                btnSesliOku.Enabled = false;
                DurumYaz($"Çeviri {hedef.Ad} olarak sesli okunuyor...");
                await okuyucu.OkuAsync(txtSonuc.Text, hedef);
            }
            catch (InvalidOperationException ex)
            {
                DurumYaz(IlkSatir(ex.Message), hata: true);
                HataGoster(ex.Message, "Sesli okuma", MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                DurumYaz("Sesli okuma yapılamadı: " + ex.Message, hata: true);
            }
            finally
            {
                btnSesliOku.Enabled = true;
            }
        }

        private void btnDurdur_Click(object? sender, EventArgs e)
        {
            okuyucu.Durdur();
            DurumYaz("Sesli okuma durduruldu.");
        }

        // ---------------- Geçmiş ----------------

        private void GecmisiYukle()
        {
            try
            {
                gecmis.Yukle();
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
            {
                DurumYaz("Çeviri geçmişi yüklenemedi: " + ex.Message, hata: true);
            }
            GecmisiGoster();
        }

        private void GecmisiKaydet()
        {
            try
            {
                gecmis.Kaydet();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                DurumYaz("Çeviri geçmişi diske kaydedilemedi: " + ex.Message, hata: true);
            }
        }

        private void GecmisiGoster()
        {
            lvGecmis.BeginUpdate();
            lvGecmis.Items.Clear();
            foreach (CeviriSonucu k in gecmis.Kayitlar)
            {
                ListViewItem oge = new ListViewItem(k.Tarih.ToString("dd.MM HH:mm:ss"));
                oge.SubItems.Add(k.DilYonu);
                oge.SubItems.Add(TekSatir(k.KaynakMetin));
                oge.SubItems.Add(TekSatir(k.CevrilenMetin));
                oge.Tag = k;
                lvGecmis.Items.Add(oge);
            }
            lvGecmis.EndUpdate();
            lblKayitSayisi.Text = $"{gecmis.Kayitlar.Count} kayıt";
            btnDisaAktar.Enabled = btnGecmisiTemizle.Enabled = gecmis.Kayitlar.Count > 0;
        }

        private void lvGecmis_DoubleClick(object? sender, EventArgs e)
        {
            if (iptalKaynagi != null || lvGecmis.SelectedItems.Count == 0 || lvGecmis.SelectedItems[0].Tag is not CeviriSonucu k)
                return;

            if (k.KaynakDil != null) cmbKaynak.SelectedItem = k.KaynakDil;
            if (k.HedefDil != null) cmbHedef.SelectedItem = k.HedefDil;
            txtKaynak.Text = k.KaynakMetin;
            txtSonuc.Text = k.CevrilenMetin;
            lblEslesme.Text = $"Eşleşme oranı: %{k.EslesmeOrani * 100:0}";
            DurumYaz($"Geçmişten yüklendi ({k.Tarih:dd.MM.yyyy HH:mm}).");
        }

        private void btnDisaAktar_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "Çeviri geçmişini kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt|CSV dosyası (*.csv)|*.csv|JSON dosyası (*.json)|*.json",
                FileName = $"ceviri-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}.txt"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;
            try
            {
                gecmis.DisaAktar(dlg.FileName);
                DurumYaz($"{gecmis.Kayitlar.Count} kayıt kaydedildi: {dlg.FileName}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                HataGoster("Dosya kaydedilemedi:" + Environment.NewLine + ex.Message, "Kaydetme hatası", MessageBoxIcon.Error);
            }
        }

        private void btnGecmisiTemizle_Click(object? sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show(this, $"{gecmis.Kayitlar.Count} kayıtlık çeviri geçmişi silinsin mi?",
                "Geçmişi temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;
            gecmis.Temizle();
            GecmisiKaydet();
            GecmisiGoster();
            DurumYaz("Çeviri geçmişi temizlendi.");
        }

        // ---------------- Yardımcılar ----------------

        /// <summary>İstek sürerken çift tıklamayı ve dil değiştirmeyi engeller, ilerleme çubuğunu gösterir.</summary>
        private void IslemDurumu(bool suruyor)
        {
            btnCevir.Enabled = !suruyor;
            btnIptal.Enabled = suruyor;
            cmbKaynak.Enabled = cmbHedef.Enabled = btnDegistir.Enabled = !suruyor;
            txtKaynak.ReadOnly = suruyor;
            pbIslem.Visible = suruyor;
            UseWaitCursor = false;
        }

        private void DurumYaz(string mesaj, bool hata = false)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
        }

        private void HataGoster(string mesaj, string baslik, MessageBoxIcon simge)
        {
            MessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, simge);
        }

        private static string HataBasligi(HataTuru tur) => tur switch
        {
            HataTuru.GecersizGirdi => "Geçersiz girdi",
            HataTuru.BaglantiYok => "Bağlantı hatası",
            HataTuru.ZamanAsimi => "Zaman aşımı",
            HataTuru.KotaDoldu => "Kota doldu",
            HataTuru.GecersizCevap => "Geçersiz servis cevabı",
            _ => "Servis hatası"
        };

        private static string IlkSatir(string metin)
        {
            int i = metin.IndexOfAny(new[] { '\r', '\n' });
            return i < 0 ? metin : metin[..i];
        }

        private static string TekSatir(string metin) => metin.Replace("\r", " ").Replace("\n", " ");

        private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            iptalKaynagi?.Cancel();
            if (cmbKaynak.SelectedItem is Dil kaynak && cmbHedef.SelectedItem is Dil hedef)
                new DilTercihi { KaynakDilKodu = kaynak.Kod, HedefDilKodu = hedef.Kod }.Kaydet();
            okuyucu.Dispose();
            (servis as IDisposable)?.Dispose();
        }
    }
}

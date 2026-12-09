namespace Translator
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblKaynakDil = new Label();
            cmbKaynak = new ComboBox();
            btnDegistir = new Button();
            lblHedefDil = new Label();
            cmbHedef = new ComboBox();
            lblServis = new Label();
            txtKaynak = new TextBox();
            txtSonuc = new TextBox();
            lblBayt = new Label();
            lblEslesme = new Label();
            btnCevir = new Button();
            btnIptal = new Button();
            btnTemizle = new Button();
            btnKopyala = new Button();
            btnSesliOku = new Button();
            btnDurdur = new Button();
            grpGecmis = new GroupBox();
            lvGecmis = new ListView();
            colTarih = new ColumnHeader();
            colDiller = new ColumnHeader();
            colMetin = new ColumnHeader();
            colCeviri = new ColumnHeader();
            btnDisaAktar = new Button();
            btnGecmisiTemizle = new Button();
            lblKayitSayisi = new Label();
            durumCubugu = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            pbIslem = new ToolStripProgressBar();
            ipucu = new ToolTip(components);
            grpGecmis.SuspendLayout();
            durumCubugu.SuspendLayout();
            SuspendLayout();
            //
            // lblKaynakDil
            //
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Location = new Point(12, 17);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Text = "Kaynak dil:";
            //
            // cmbKaynak
            //
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.Location = new Point(95, 13);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(200, 23);
            cmbKaynak.TabIndex = 0;
            //
            // btnDegistir
            //
            btnDegistir.Font = new Font("Segoe UI", 11F);
            btnDegistir.Location = new Point(305, 10);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(46, 30);
            btnDegistir.TabIndex = 1;
            btnDegistir.Text = "⇄";
            ipucu.SetToolTip(btnDegistir, "Kaynak ve hedef dili yer değiştir (Ctrl+D)");
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            //
            // lblHedefDil
            //
            lblHedefDil.AutoSize = true;
            lblHedefDil.Location = new Point(362, 17);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Text = "Hedef dil:";
            //
            // cmbHedef
            //
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.Location = new Point(435, 13);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(200, 23);
            cmbHedef.TabIndex = 2;
            //
            // lblServis
            //
            lblServis.ForeColor = SystemColors.GrayText;
            lblServis.Location = new Point(645, 15);
            lblServis.Name = "lblServis";
            lblServis.Size = new Size(343, 20);
            lblServis.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtKaynak
            //
            txtKaynak.Font = new Font("Segoe UI", 11F);
            txtKaynak.Location = new Point(12, 50);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.PlaceholderText = "Çevrilecek metni buraya yazın...";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(482, 200);
            txtKaynak.TabIndex = 3;
            txtKaynak.TextChanged += txtKaynak_TextChanged;
            //
            // txtSonuc
            //
            txtSonuc.BackColor = SystemColors.Window;
            txtSonuc.Font = new Font("Segoe UI", 11F);
            txtSonuc.Location = new Point(506, 50);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.PlaceholderText = "Çeviri burada görünecek";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(482, 200);
            txtSonuc.TabIndex = 7;
            //
            // lblBayt
            //
            lblBayt.ForeColor = SystemColors.GrayText;
            lblBayt.Location = new Point(334, 254);
            lblBayt.Name = "lblBayt";
            lblBayt.Size = new Size(160, 18);
            lblBayt.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblEslesme
            //
            lblEslesme.ForeColor = SystemColors.GrayText;
            lblEslesme.Location = new Point(806, 254);
            lblEslesme.Name = "lblEslesme";
            lblEslesme.Size = new Size(182, 18);
            lblEslesme.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnCevir
            //
            btnCevir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCevir.Location = new Point(12, 278);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(170, 34);
            btnCevir.TabIndex = 4;
            btnCevir.Text = "&Çevir  (Ctrl+Enter)";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            //
            // btnIptal
            //
            btnIptal.Location = new Point(188, 278);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(90, 34);
            btnIptal.TabIndex = 5;
            btnIptal.Text = "İ&ptal";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(284, 278);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(90, 34);
            btnTemizle.TabIndex = 6;
            btnTemizle.Text = "&Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKopyala
            //
            btnKopyala.Location = new Point(506, 278);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(100, 34);
            btnKopyala.TabIndex = 8;
            btnKopyala.Text = "&Kopyala";
            btnKopyala.UseVisualStyleBackColor = true;
            btnKopyala.Click += btnKopyala_Click;
            //
            // btnSesliOku
            //
            btnSesliOku.Location = new Point(612, 278);
            btnSesliOku.Name = "btnSesliOku";
            btnSesliOku.Size = new Size(110, 34);
            btnSesliOku.TabIndex = 9;
            btnSesliOku.Text = "Sesli &Oku";
            btnSesliOku.UseVisualStyleBackColor = true;
            btnSesliOku.Click += btnSesliOku_Click;
            //
            // btnDurdur
            //
            btnDurdur.Location = new Point(728, 278);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(90, 34);
            btnDurdur.TabIndex = 10;
            btnDurdur.Text = "&Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            //
            // grpGecmis
            //
            grpGecmis.Controls.Add(lvGecmis);
            grpGecmis.Controls.Add(btnDisaAktar);
            grpGecmis.Controls.Add(btnGecmisiTemizle);
            grpGecmis.Controls.Add(lblKayitSayisi);
            grpGecmis.Location = new Point(12, 326);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new Size(976, 290);
            grpGecmis.TabIndex = 11;
            grpGecmis.TabStop = false;
            grpGecmis.Text = "Çeviri geçmişi (geri yüklemek için çift tıklayın)";
            //
            // lvGecmis
            //
            lvGecmis.Columns.AddRange(new ColumnHeader[] { colTarih, colDiller, colMetin, colCeviri });
            lvGecmis.FullRowSelect = true;
            lvGecmis.GridLines = true;
            lvGecmis.Location = new Point(10, 24);
            lvGecmis.MultiSelect = false;
            lvGecmis.Name = "lvGecmis";
            lvGecmis.Size = new Size(956, 216);
            lvGecmis.TabIndex = 0;
            lvGecmis.UseCompatibleStateImageBehavior = false;
            lvGecmis.View = View.Details;
            lvGecmis.DoubleClick += lvGecmis_DoubleClick;
            //
            // colTarih
            //
            colTarih.Text = "Zaman";
            colTarih.Width = 105;
            //
            // colDiller
            //
            colDiller.Text = "Diller";
            colDiller.Width = 80;
            //
            // colMetin
            //
            colMetin.Text = "Metin";
            colMetin.Width = 375;
            //
            // colCeviri
            //
            colCeviri.Text = "Çeviri";
            colCeviri.Width = 375;
            //
            // btnDisaAktar
            //
            btnDisaAktar.Location = new Point(10, 248);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(160, 32);
            btnDisaAktar.TabIndex = 1;
            btnDisaAktar.Text = "Dosyaya Kaydet (&A)...";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            //
            // btnGecmisiTemizle
            //
            btnGecmisiTemizle.Location = new Point(176, 248);
            btnGecmisiTemizle.Name = "btnGecmisiTemizle";
            btnGecmisiTemizle.Size = new Size(140, 32);
            btnGecmisiTemizle.TabIndex = 2;
            btnGecmisiTemizle.Text = "Geçmişi Te&mizle";
            btnGecmisiTemizle.UseVisualStyleBackColor = true;
            btnGecmisiTemizle.Click += btnGecmisiTemizle_Click;
            //
            // lblKayitSayisi
            //
            lblKayitSayisi.ForeColor = SystemColors.GrayText;
            lblKayitSayisi.Location = new Point(766, 255);
            lblKayitSayisi.Name = "lblKayitSayisi";
            lblKayitSayisi.Size = new Size(200, 18);
            lblKayitSayisi.TextAlign = ContentAlignment.MiddleRight;
            //
            // durumCubugu
            //
            durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, pbIslem });
            durumCubugu.Location = new Point(0, 628);
            durumCubugu.Name = "durumCubugu";
            durumCubugu.Size = new Size(1000, 24);
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pbIslem
            //
            pbIslem.MarqueeAnimationSpeed = 30;
            pbIslem.Name = "pbIslem";
            pbIslem.Size = new Size(140, 18);
            pbIslem.Style = ProgressBarStyle.Marquee;
            pbIslem.Visible = false;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 652);
            Controls.Add(lblKaynakDil);
            Controls.Add(cmbKaynak);
            Controls.Add(btnDegistir);
            Controls.Add(lblHedefDil);
            Controls.Add(cmbHedef);
            Controls.Add(lblServis);
            Controls.Add(txtKaynak);
            Controls.Add(txtSonuc);
            Controls.Add(lblBayt);
            Controls.Add(lblEslesme);
            Controls.Add(btnCevir);
            Controls.Add(btnIptal);
            Controls.Add(btnTemizle);
            Controls.Add(btnKopyala);
            Controls.Add(btnSesliOku);
            Controls.Add(btnDurdur);
            Controls.Add(grpGecmis);
            Controls.Add(durumCubugu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Translator — Çok Dilli Sözlük ve Çeviri";
            grpGecmis.ResumeLayout(false);
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynakDil;
        private ComboBox cmbKaynak;
        private Button btnDegistir;
        private Label lblHedefDil;
        private ComboBox cmbHedef;
        private Label lblServis;
        private TextBox txtKaynak;
        private TextBox txtSonuc;
        private Label lblBayt;
        private Label lblEslesme;
        private Button btnCevir;
        private Button btnIptal;
        private Button btnTemizle;
        private Button btnKopyala;
        private Button btnSesliOku;
        private Button btnDurdur;
        private GroupBox grpGecmis;
        private ListView lvGecmis;
        private ColumnHeader colTarih;
        private ColumnHeader colDiller;
        private ColumnHeader colMetin;
        private ColumnHeader colCeviri;
        private Button btnDisaAktar;
        private Button btnGecmisiTemizle;
        private Label lblKayitSayisi;
        private StatusStrip durumCubugu;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar pbIslem;
        private ToolTip ipucu;
    }
}

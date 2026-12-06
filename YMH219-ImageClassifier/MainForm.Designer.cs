namespace YMH219_ImageClassifier
{
    partial class MainForm
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizler.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();
            this.pnlDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.pbIslem = new System.Windows.Forms.ProgressBar();
            this.grpGorsel = new System.Windows.Forms.GroupBox();
            this.picGorsel = new System.Windows.Forms.PictureBox();
            this.lblDosyaAdi = new System.Windows.Forms.Label();
            this.btnGorselSec = new System.Windows.Forms.Button();
            this.btnKlasorTahmin = new System.Windows.Forms.Button();
            this.grpTahmin = new System.Windows.Forms.GroupBox();
            this.lblTahminBaslik = new System.Windows.Forms.Label();
            this.lblTahmin = new System.Windows.Forms.Label();
            this.lblGuven = new System.Windows.Forms.Label();
            this.pbGuven = new System.Windows.Forms.ProgressBar();
            this.lblSkorAciklama = new System.Windows.Forms.Label();
            this.lvSkorlar = new System.Windows.Forms.ListView();
            this.lvSkorlarKolon1 = new System.Windows.Forms.ColumnHeader();
            this.lvSkorlarKolon2 = new System.Windows.Forms.ColumnHeader();
            this.lvSkorlarKolon3 = new System.Windows.Forms.ColumnHeader();
            this.grpModel = new System.Windows.Forms.GroupBox();
            this.lblModelDurum = new System.Windows.Forms.Label();
            this.lblVeriSeti = new System.Windows.Forms.Label();
            this.btnModeliEgit = new System.Windows.Forms.Button();
            this.btnVeriSetiSec = new System.Windows.Forms.Button();
            this.btnModelYukle = new System.Windows.Forms.Button();
            this.lblModelAciklama = new System.Windows.Forms.Label();
            this.grpSonuclar = new System.Windows.Forms.GroupBox();
            this.lvSonuclar = new System.Windows.Forms.ListView();
            this.lvSonuclarKolon1 = new System.Windows.Forms.ColumnHeader();
            this.lvSonuclarKolon2 = new System.Windows.Forms.ColumnHeader();
            this.lvSonuclarKolon3 = new System.Windows.Forms.ColumnHeader();
            this.btnSonuclariKaydet = new System.Windows.Forms.Button();
            this.btnSonuclariTemizle = new System.Windows.Forms.Button();
            this.lblSonucSayisi = new System.Windows.Forms.Label();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlDurum.SuspendLayout();
            this.grpGorsel.SuspendLayout();
            this.grpTahmin.SuspendLayout();
            this.grpModel.SuspendLayout();
            this.grpSonuclar.SuspendLayout();
            this.grpLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGorsel)).BeginInit();
            this.SuspendLayout();
            // pnlDurum
            this.pnlDurum.BackColor = System.Drawing.Color.DimGray;
            this.pnlDurum.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDurum.Name = "pnlDurum";
            this.pnlDurum.Size = new System.Drawing.Size(1180, 34);
            this.Controls.Add(this.pnlDurum);
            // lblDurum
            this.lblDurum.AutoSize = false;
            this.lblDurum.Location = new System.Drawing.Point(12, 8);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(800, 20);
            this.lblDurum.Text = "Hazır";
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.pnlDurum.Controls.Add(this.lblDurum);
            // pbIslem
            this.pbIslem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbIslem.Location = new System.Drawing.Point(948, 7);
            this.pbIslem.MarqueeAnimationSpeed = 30;
            this.pbIslem.Name = "pbIslem";
            this.pbIslem.Size = new System.Drawing.Size(220, 20);
            this.pbIslem.Visible = false;
            this.pnlDurum.Controls.Add(this.pbIslem);
            // grpGorsel
            this.grpGorsel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpGorsel.Location = new System.Drawing.Point(12, 44);
            this.grpGorsel.Name = "grpGorsel";
            this.grpGorsel.Size = new System.Drawing.Size(480, 480);
            this.grpGorsel.Text = "Görsel";
            this.Controls.Add(this.grpGorsel);
            // picGorsel
            this.picGorsel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.picGorsel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picGorsel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picGorsel.Location = new System.Drawing.Point(12, 24);
            this.picGorsel.Name = "picGorsel";
            this.picGorsel.Size = new System.Drawing.Size(456, 370);
            this.picGorsel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGorsel.TabStop = false;
            this.grpGorsel.Controls.Add(this.picGorsel);
            // lblDosyaAdi
            this.lblDosyaAdi.AutoSize = false;
            this.lblDosyaAdi.Location = new System.Drawing.Point(12, 398);
            this.lblDosyaAdi.Name = "lblDosyaAdi";
            this.lblDosyaAdi.Size = new System.Drawing.Size(456, 20);
            this.lblDosyaAdi.Text = "Henüz görsel seçilmedi";
            this.lblDosyaAdi.ForeColor = System.Drawing.Color.DimGray;
            this.grpGorsel.Controls.Add(this.lblDosyaAdi);
            // btnGorselSec
            this.btnGorselSec.Location = new System.Drawing.Point(12, 424);
            this.btnGorselSec.Name = "btnGorselSec";
            this.btnGorselSec.Size = new System.Drawing.Size(222, 44);
            this.btnGorselSec.TabIndex = 1;
            this.btnGorselSec.Text = "Görsel Seç ve Tahmin Et";
            this.btnGorselSec.UseVisualStyleBackColor = true;
            this.btnGorselSec.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnGorselSec.Click += new System.EventHandler(this.btnGorselSec_Click);
            this.grpGorsel.Controls.Add(this.btnGorselSec);
            // btnKlasorTahmin
            this.btnKlasorTahmin.Location = new System.Drawing.Point(246, 424);
            this.btnKlasorTahmin.Name = "btnKlasorTahmin";
            this.btnKlasorTahmin.Size = new System.Drawing.Size(222, 44);
            this.btnKlasorTahmin.TabIndex = 2;
            this.btnKlasorTahmin.Text = "Klasördeki Tümünü Tahmin Et";
            this.btnKlasorTahmin.UseVisualStyleBackColor = true;
            this.btnKlasorTahmin.Click += new System.EventHandler(this.btnKlasorTahmin_Click);
            this.grpGorsel.Controls.Add(this.btnKlasorTahmin);
            // grpTahmin
            this.grpTahmin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTahmin.Location = new System.Drawing.Point(504, 44);
            this.grpTahmin.Name = "grpTahmin";
            this.grpTahmin.Size = new System.Drawing.Size(664, 240);
            this.grpTahmin.Text = "Tahmin Sonucu";
            this.Controls.Add(this.grpTahmin);
            // lblTahminBaslik
            this.lblTahminBaslik.AutoSize = true;
            this.lblTahminBaslik.Location = new System.Drawing.Point(16, 28);
            this.lblTahminBaslik.Name = "lblTahminBaslik";
            this.lblTahminBaslik.Text = "Tahmin edilen kategori:";
            this.grpTahmin.Controls.Add(this.lblTahminBaslik);
            // lblTahmin
            this.lblTahmin.AutoSize = false;
            this.lblTahmin.Location = new System.Drawing.Point(14, 50);
            this.lblTahmin.Name = "lblTahmin";
            this.lblTahmin.Size = new System.Drawing.Size(320, 46);
            this.lblTahmin.Text = "—";
            this.lblTahmin.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.grpTahmin.Controls.Add(this.lblTahmin);
            // lblGuven
            this.lblGuven.AutoSize = false;
            this.lblGuven.Location = new System.Drawing.Point(16, 108);
            this.lblGuven.Name = "lblGuven";
            this.lblGuven.Size = new System.Drawing.Size(300, 22);
            this.lblGuven.Text = "Güven skoru: —";
            this.lblGuven.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.grpTahmin.Controls.Add(this.lblGuven);
            // pbGuven
            this.pbGuven.Location = new System.Drawing.Point(18, 136);
            this.pbGuven.Name = "pbGuven";
            this.pbGuven.Size = new System.Drawing.Size(300, 22);
            this.grpTahmin.Controls.Add(this.pbGuven);
            // lblSkorAciklama
            this.lblSkorAciklama.AutoSize = false;
            this.lblSkorAciklama.Location = new System.Drawing.Point(16, 172);
            this.lblSkorAciklama.Name = "lblSkorAciklama";
            this.lblSkorAciklama.Size = new System.Drawing.Size(310, 56);
            this.lblSkorAciklama.Text = "Sağdaki tabloda modelin her kategori için verdiği olasılıklar listelenir (toplamı %100).";
            this.lblSkorAciklama.ForeColor = System.Drawing.Color.DimGray;
            this.grpTahmin.Controls.Add(this.lblSkorAciklama);
            // lvSkorlar
            this.lvSkorlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lvSkorlar.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.lvSkorlarKolon1, this.lvSkorlarKolon2, this.lvSkorlarKolon3 });
            this.lvSkorlar.FullRowSelect = true;
            this.lvSkorlar.GridLines = true;
            this.lvSkorlar.HideSelection = false;
            this.lvSkorlar.MultiSelect = false;
            this.lvSkorlar.Location = new System.Drawing.Point(340, 24);
            this.lvSkorlar.Name = "lvSkorlar";
            this.lvSkorlar.Size = new System.Drawing.Size(308, 202);
            this.lvSkorlar.UseCompatibleStateImageBehavior = false;
            this.lvSkorlar.View = System.Windows.Forms.View.Details;
            this.lvSkorlarKolon1.Text = "Kategori";
            this.lvSkorlarKolon1.Width = 110;
            this.lvSkorlarKolon2.Text = "Olasılık";
            this.lvSkorlarKolon2.Width = 75;
            this.lvSkorlarKolon3.Text = "";
            this.lvSkorlarKolon3.Width = 110;
            this.grpTahmin.Controls.Add(this.lvSkorlar);
            // grpModel
            this.grpModel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpModel.Location = new System.Drawing.Point(504, 294);
            this.grpModel.Name = "grpModel";
            this.grpModel.Size = new System.Drawing.Size(664, 230);
            this.grpModel.Text = "Model (ML.NET)";
            this.Controls.Add(this.grpModel);
            // lblModelDurum
            this.lblModelDurum.AutoSize = false;
            this.lblModelDurum.Location = new System.Drawing.Point(16, 26);
            this.lblModelDurum.Name = "lblModelDurum";
            this.lblModelDurum.Size = new System.Drawing.Size(632, 44);
            this.lblModelDurum.Text = "Model yükleniyor...";
            this.grpModel.Controls.Add(this.lblModelDurum);
            // lblVeriSeti
            this.lblVeriSeti.AutoSize = false;
            this.lblVeriSeti.Location = new System.Drawing.Point(16, 74);
            this.lblVeriSeti.Name = "lblVeriSeti";
            this.lblVeriSeti.Size = new System.Drawing.Size(632, 40);
            this.lblVeriSeti.Text = "Veri seti: —";
            this.grpModel.Controls.Add(this.lblVeriSeti);
            // btnModeliEgit
            this.btnModeliEgit.Location = new System.Drawing.Point(16, 120);
            this.btnModeliEgit.Name = "btnModeliEgit";
            this.btnModeliEgit.Size = new System.Drawing.Size(200, 44);
            this.btnModeliEgit.TabIndex = 3;
            this.btnModeliEgit.Text = "Modeli Eğit";
            this.btnModeliEgit.UseVisualStyleBackColor = true;
            this.btnModeliEgit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnModeliEgit.Click += new System.EventHandler(this.btnModeliEgit_Click);
            this.grpModel.Controls.Add(this.btnModeliEgit);
            // btnVeriSetiSec
            this.btnVeriSetiSec.Location = new System.Drawing.Point(228, 120);
            this.btnVeriSetiSec.Name = "btnVeriSetiSec";
            this.btnVeriSetiSec.Size = new System.Drawing.Size(200, 44);
            this.btnVeriSetiSec.TabIndex = 4;
            this.btnVeriSetiSec.Text = "Veri Seti Klasörü Seç...";
            this.btnVeriSetiSec.UseVisualStyleBackColor = true;
            this.btnVeriSetiSec.Click += new System.EventHandler(this.btnVeriSetiSec_Click);
            this.grpModel.Controls.Add(this.btnVeriSetiSec);
            // btnModelYukle
            this.btnModelYukle.Location = new System.Drawing.Point(440, 120);
            this.btnModelYukle.Name = "btnModelYukle";
            this.btnModelYukle.Size = new System.Drawing.Size(208, 44);
            this.btnModelYukle.TabIndex = 5;
            this.btnModelYukle.Text = "Model Dosyası Yükle...";
            this.btnModelYukle.UseVisualStyleBackColor = true;
            this.btnModelYukle.Click += new System.EventHandler(this.btnModelYukle_Click);
            this.grpModel.Controls.Add(this.btnModelYukle);
            // lblModelAciklama
            this.lblModelAciklama.AutoSize = false;
            this.lblModelAciklama.Location = new System.Drawing.Point(16, 174);
            this.lblModelAciklama.Name = "lblModelAciklama";
            this.lblModelAciklama.Size = new System.Drawing.Size(632, 44);
            this.lblModelAciklama.Text = "Eğitim: ResNet-50 ile transfer learning (ImageClassificationTrainer). Verinin %80'i eğitim, %20'si test için kullanılır. Model %AppData%\\YMH219-ImageClassifier\\model.zip olarak kaydedilir.";
            this.lblModelAciklama.ForeColor = System.Drawing.Color.DimGray;
            this.grpModel.Controls.Add(this.lblModelAciklama);
            // grpSonuclar
            this.grpSonuclar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.grpSonuclar.Location = new System.Drawing.Point(12, 534);
            this.grpSonuclar.Name = "grpSonuclar";
            this.grpSonuclar.Size = new System.Drawing.Size(580, 226);
            this.grpSonuclar.Text = "Tahmin Sonuçları";
            this.Controls.Add(this.grpSonuclar);
            // lvSonuclar
            this.lvSonuclar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lvSonuclar.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.lvSonuclarKolon1, this.lvSonuclarKolon2, this.lvSonuclarKolon3 });
            this.lvSonuclar.FullRowSelect = true;
            this.lvSonuclar.GridLines = true;
            this.lvSonuclar.HideSelection = false;
            this.lvSonuclar.MultiSelect = false;
            this.lvSonuclar.Location = new System.Drawing.Point(12, 24);
            this.lvSonuclar.Name = "lvSonuclar";
            this.lvSonuclar.Size = new System.Drawing.Size(556, 148);
            this.lvSonuclar.UseCompatibleStateImageBehavior = false;
            this.lvSonuclar.View = System.Windows.Forms.View.Details;
            this.lvSonuclar.SelectedIndexChanged += new System.EventHandler(this.lvSonuclar_SelectedIndexChanged);
            this.lvSonuclarKolon1.Text = "Dosya";
            this.lvSonuclarKolon1.Width = 270;
            this.lvSonuclarKolon2.Text = "Tahmin";
            this.lvSonuclarKolon2.Width = 150;
            this.lvSonuclarKolon3.Text = "Güven";
            this.lvSonuclarKolon3.Width = 100;
            this.grpSonuclar.Controls.Add(this.lvSonuclar);
            // btnSonuclariKaydet
            this.btnSonuclariKaydet.Location = new System.Drawing.Point(12, 180);
            this.btnSonuclariKaydet.Name = "btnSonuclariKaydet";
            this.btnSonuclariKaydet.Size = new System.Drawing.Size(180, 34);
            this.btnSonuclariKaydet.TabIndex = 6;
            this.btnSonuclariKaydet.Text = "Sonuçları Kaydet (CSV)";
            this.btnSonuclariKaydet.UseVisualStyleBackColor = true;
            this.btnSonuclariKaydet.Click += new System.EventHandler(this.btnSonuclariKaydet_Click);
            this.grpSonuclar.Controls.Add(this.btnSonuclariKaydet);
            // btnSonuclariTemizle
            this.btnSonuclariTemizle.Location = new System.Drawing.Point(202, 180);
            this.btnSonuclariTemizle.Name = "btnSonuclariTemizle";
            this.btnSonuclariTemizle.Size = new System.Drawing.Size(130, 34);
            this.btnSonuclariTemizle.TabIndex = 7;
            this.btnSonuclariTemizle.Text = "Listeyi Temizle";
            this.btnSonuclariTemizle.UseVisualStyleBackColor = true;
            this.btnSonuclariTemizle.Click += new System.EventHandler(this.btnSonuclariTemizle_Click);
            this.grpSonuclar.Controls.Add(this.btnSonuclariTemizle);
            // lblSonucSayisi
            this.lblSonucSayisi.AutoSize = false;
            this.lblSonucSayisi.Location = new System.Drawing.Point(346, 189);
            this.lblSonucSayisi.Name = "lblSonucSayisi";
            this.lblSonucSayisi.Size = new System.Drawing.Size(200, 20);
            this.lblSonucSayisi.Text = "0 sonuç";
            this.lblSonucSayisi.ForeColor = System.Drawing.Color.DimGray;
            this.grpSonuclar.Controls.Add(this.lblSonucSayisi);
            // grpLog
            this.grpLog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLog.Location = new System.Drawing.Point(604, 534);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(564, 226);
            this.grpLog.Text = "Eğitim / İşlem Günlüğü";
            this.Controls.Add(this.grpLog);
            // txtLog
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtLog.Location = new System.Drawing.Point(12, 24);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(540, 190);
            this.grpLog.Controls.Add(this.txtLog);
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 772);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1196, 811);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - ML.NET Görüntü Sınıflandırma";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picGorsel)).EndInit();
            this.pnlDurum.ResumeLayout(false);
            this.pnlDurum.PerformLayout();
            this.grpGorsel.ResumeLayout(false);
            this.grpTahmin.ResumeLayout(false);
            this.grpModel.ResumeLayout(false);
            this.grpSonuclar.ResumeLayout(false);
            this.grpLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ProgressBar pbIslem;
        private System.Windows.Forms.GroupBox grpGorsel;
        private System.Windows.Forms.PictureBox picGorsel;
        private System.Windows.Forms.Label lblDosyaAdi;
        private System.Windows.Forms.Button btnGorselSec;
        private System.Windows.Forms.Button btnKlasorTahmin;
        private System.Windows.Forms.GroupBox grpTahmin;
        private System.Windows.Forms.Label lblTahminBaslik;
        private System.Windows.Forms.Label lblTahmin;
        private System.Windows.Forms.Label lblGuven;
        private System.Windows.Forms.ProgressBar pbGuven;
        private System.Windows.Forms.Label lblSkorAciklama;
        private System.Windows.Forms.ListView lvSkorlar;
        private System.Windows.Forms.ColumnHeader lvSkorlarKolon1;
        private System.Windows.Forms.ColumnHeader lvSkorlarKolon2;
        private System.Windows.Forms.ColumnHeader lvSkorlarKolon3;
        private System.Windows.Forms.GroupBox grpModel;
        private System.Windows.Forms.Label lblModelDurum;
        private System.Windows.Forms.Label lblVeriSeti;
        private System.Windows.Forms.Button btnModeliEgit;
        private System.Windows.Forms.Button btnVeriSetiSec;
        private System.Windows.Forms.Button btnModelYukle;
        private System.Windows.Forms.Label lblModelAciklama;
        private System.Windows.Forms.GroupBox grpSonuclar;
        private System.Windows.Forms.ListView lvSonuclar;
        private System.Windows.Forms.ColumnHeader lvSonuclarKolon1;
        private System.Windows.Forms.ColumnHeader lvSonuclarKolon2;
        private System.Windows.Forms.ColumnHeader lvSonuclarKolon3;
        private System.Windows.Forms.Button btnSonuclariKaydet;
        private System.Windows.Forms.Button btnSonuclariTemizle;
        private System.Windows.Forms.Label lblSonucSayisi;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.ToolTip toolTip;
    }
}

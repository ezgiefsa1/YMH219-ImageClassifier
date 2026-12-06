using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_ImageClassifier
{
    public partial class MainForm : Form
    {
        private readonly string _uygulamaKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-ImageClassifier");

        private string _modelYolu;
        private string _veriSetiKlasoru;
        private GoruntuSiniflandirici _siniflandirici;

        // Tek tek veya toplu yapılan tüm tahminler (CSV'ye kaydedilir)
        private readonly List<TahminSonucu> _sonuclar = new List<TahminSonucu>();
        private bool _islemSuruyor;

        public MainForm()
        {
            InitializeComponent();
            KeyPreview = true;
            KeyDown += MainForm_KeyDown;
        }

        /// <summary>F12: pencerenin ekran görüntüsünü PNG olarak kaydeder (README için).</summary>
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.F12) return;
            e.Handled = true;
            try
            {
                string klasor = Path.Combine(_uygulamaKlasoru, "EkranGoruntuleri");
                Directory.CreateDirectory(klasor);
                string dosya = Path.Combine(klasor, $"ekran_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                using (var bmp = new Bitmap(Width, Height))
                {
                    DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                    bmp.Save(dosya, System.Drawing.Imaging.ImageFormat.Png);
                }
                LogYaz("Ekran görüntüsü kaydedildi: " + dosya);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Runtime.InteropServices.ExternalException)
            {
                HataGoster("Ekran görüntüsü kaydedilemedi", ex.Message);
            }
        }

        // ------------------------------------------------------------------
        // Açılış / kapanış
        // ------------------------------------------------------------------

        private void MainForm_Load(object sender, EventArgs e)
        {
            _modelYolu = Path.Combine(_uygulamaKlasoru, "model.zip");
            _veriSetiKlasoru = Path.Combine(Application.StartupPath, "VeriSeti");
            _siniflandirici = new GoruntuSiniflandirici(Path.Combine(_uygulamaKlasoru, "GeciciGorseller"));

            VeriSetiBilgisiniGoster();
            TahminiTemizle();

            if (File.Exists(_modelYolu))
            {
                ModeliYukleVeGoster(_modelYolu, sessiz: true);
            }
            else
            {
                lblModelDurum.Text = "Model yok. Önce \"Modeli Eğit\" ile örnek veri setinden model oluşturun.";
                DurumGoster("Model yok — önce modeli eğitin", Color.DarkOrange);
            }
            ButonlariGuncelle();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_islemSuruyor)
            {
                MessageBox.Show("Eğitim veya tahmin devam ediyor. Lütfen bitmesini bekleyin.",
                    "İşlem sürüyor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
                return;
            }
            _siniflandirici?.Dispose();
            picGorsel.Image?.Dispose();
        }

        // ------------------------------------------------------------------
        // Tek görsel tahmini
        // ------------------------------------------------------------------

        private async void btnGorselSec_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Sınıflandırılacak görseli seçin";
                dlg.Filter = "Görseller (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm dosyalar (*.*)|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                await GorseliTahminEt(dlg.FileName);
            }
        }

        private async Task GorseliTahminEt(string yol)
        {
            if (!GorseliGoster(yol)) return;
            TahminiTemizle();

            if (!_siniflandirici.ModelYuklu)
            {
                DurumGoster("Model yüklü değil — tahmin yapılamadı", Color.DarkOrange);
                MessageBox.Show("Görsel gösterildi fakat model yüklü olmadığı için tahmin yapılamadı.\n\n" +
                    "Önce \"Modeli Eğit\" ile model oluşturun veya \"Model Yükle\" ile bir model dosyası seçin.",
                    "Model yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IslemBasladi("Tahmin ediliyor...", belirsiz: true);
            try
            {
                TahminSonucu sonuc = await Task.Run(() => _siniflandirici.Tahmin(yol));
                TahminiGoster(sonuc);
                SonucEkle(sonuc);
                DurumGoster($"Tahmin: {sonuc}", Color.SeaGreen);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidDataException || ex is InvalidOperationException)
            {
                HataGoster("Tahmin yapılamadı", ex.Message);
            }
            finally
            {
                IslemBitti();
            }
        }

        /// <summary>
        /// Görseli PictureBox'ta gösterir. Dosya kilitli kalmasın diye önce belleğe okunur.
        /// </summary>
        private bool GorseliGoster(string yol)
        {
            try
            {
                if (!File.Exists(yol))
                    throw new FileNotFoundException("Görsel dosyası bulunamadı.", yol);

                Image yeni;
                using (var ms = new MemoryStream(File.ReadAllBytes(yol)))
                using (var gecici = Image.FromStream(ms))
                {
                    yeni = new Bitmap(gecici);
                }
                picGorsel.Image?.Dispose();
                picGorsel.Image = yeni;
                lblDosyaAdi.Text = Path.GetFileName(yol);
                return true;
            }
            catch (FileNotFoundException ex)
            {
                HataGoster("Dosya bulunamadı", ex.Message + "\n" + yol);
            }
            catch (ArgumentException)
            {
                // Image.FromStream geçersiz görselde ArgumentException fırlatır
                HataGoster("Geçersiz görsel", "Seçilen dosya açılamadı. Bozuk ya da görsel olmayan bir dosya olabilir:\n" + Path.GetFileName(yol));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is OutOfMemoryException)
            {
                HataGoster("Dosya okunamadı", ex.Message);
            }
            return false;
        }

        private void TahminiGoster(TahminSonucu sonuc)
        {
            lblTahmin.Text = sonuc.Etiket;
            lblGuven.Text = $"Güven skoru: %{sonuc.Guven * 100:0.0}";
            pbGuven.Value = Math.Max(0, Math.Min(100, sonuc.GuvenYuzdesi));
            lblTahmin.ForeColor = sonuc.Guven >= 0.7f ? Color.SeaGreen : sonuc.Guven >= 0.4f ? Color.DarkOrange : Color.Firebrick;

            lvSkorlar.BeginUpdate();
            lvSkorlar.Items.Clear();
            foreach (var s in sonuc.TumSkorlar)
            {
                var item = new ListViewItem(s.Kategori);
                item.SubItems.Add($"%{s.Olasilik * 100:0.0}");
                item.SubItems.Add(new string('█', (int)Math.Round(s.Olasilik * 20)));
                lvSkorlar.Items.Add(item);
            }
            if (lvSkorlar.Items.Count > 0) lvSkorlar.Items[0].Font = new Font(lvSkorlar.Font, FontStyle.Bold);
            lvSkorlar.EndUpdate();
        }

        private void TahminiTemizle()
        {
            lblTahmin.Text = "—";
            lblTahmin.ForeColor = Color.DimGray;
            lblGuven.Text = "Güven skoru: —";
            pbGuven.Value = 0;
            lvSkorlar.Items.Clear();
        }

        // ------------------------------------------------------------------
        // Toplu tahmin ve sonuç listesi
        // ------------------------------------------------------------------

        private async void btnKlasorTahmin_Click(object sender, EventArgs e)
        {
            if (!_siniflandirici.ModelYuklu)
            {
                HataGoster("Model yok", "Toplu tahmin için önce modeli eğitin veya yükleyin.");
                return;
            }

            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "İçindeki tüm görseller tahmin edilecek klasörü seçin";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                var hatalar = new List<string>();
                var ilerleme = new Progress<int>(yuzde => pbIslem.Value = Math.Min(100, yuzde));
                IslemBasladi("Klasördeki görseller tahmin ediliyor...", belirsiz: false);
                try
                {
                    string klasor = dlg.SelectedPath;
                    var sonuclar = await Task.Run(() => _siniflandirici.KlasoruTahminEt(klasor, hatalar, ilerleme));
                    foreach (var s in sonuclar) SonucEkle(s);

                    if (sonuclar.Count > 0)
                    {
                        GorseliGoster(sonuclar[sonuclar.Count - 1].GorselYolu);
                        TahminiGoster(sonuclar[sonuclar.Count - 1]);
                    }

                    string ozet = $"{sonuclar.Count} görsel tahmin edildi" + (hatalar.Count > 0 ? $", {hatalar.Count} dosya atlandı" : "");
                    DurumGoster(ozet, sonuclar.Count > 0 ? Color.SeaGreen : Color.DarkOrange);
                    LogYaz(ozet + " — " + klasor);
                    foreach (string h in hatalar) LogYaz("  Atlandı: " + h);

                    if (sonuclar.Count == 0 && hatalar.Count == 0)
                        MessageBox.Show("Seçilen klasörde desteklenen görsel bulunamadı (.jpg, .jpeg, .png, .bmp, .gif).",
                            "Görsel yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else if (hatalar.Count > 0)
                        MessageBox.Show(ozet + ".\nAtlanan dosyalar için Eğitim / İşlem Günlüğü'ne bakın.",
                            "Toplu tahmin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex) when (ex is DirectoryNotFoundException || ex is IOException || ex is UnauthorizedAccessException)
                {
                    HataGoster("Klasör okunamadı", ex.Message);
                }
                finally
                {
                    IslemBitti();
                }
            }
        }

        private void SonucEkle(TahminSonucu sonuc)
        {
            _sonuclar.Add(sonuc);
            var item = new ListViewItem(Path.GetFileName(sonuc.GorselYolu)) { Tag = sonuc };
            item.SubItems.Add(sonuc.Etiket);
            item.SubItems.Add($"%{sonuc.Guven * 100:0.0}");
            lvSonuclar.Items.Add(item);
            item.EnsureVisible();
            lblSonucSayisi.Text = $"{_sonuclar.Count} sonuç";
            ButonlariGuncelle();
        }

        private void lvSonuclar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSonuclar.SelectedItems.Count == 0) return;
            if (lvSonuclar.SelectedItems[0].Tag is TahminSonucu sonuc && GorseliGoster(sonuc.GorselYolu))
                TahminiGoster(sonuc);
        }

        private void btnSonuclariKaydet_Click(object sender, EventArgs e)
        {
            if (_sonuclar.Count == 0) return;
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Tahmin sonuçlarını kaydet";
                dlg.Filter = "CSV dosyası (*.csv)|*.csv";
                dlg.FileName = $"tahmin_sonuclari_{DateTime.Now:yyyyMMdd_HHmm}.csv";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    SonucKaydedici.CsvKaydet(dlg.FileName, _sonuclar);
                    DurumGoster("Sonuçlar kaydedildi: " + Path.GetFileName(dlg.FileName), Color.SeaGreen);
                    LogYaz($"{_sonuclar.Count} sonuç kaydedildi: {dlg.FileName}");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    HataGoster("Kaydedilemedi", "Dosya yazılamadı. Excel'de açıksa kapatıp tekrar deneyin.\n\n" + ex.Message);
                }
            }
        }

        private void btnSonuclariTemizle_Click(object sender, EventArgs e)
        {
            _sonuclar.Clear();
            lvSonuclar.Items.Clear();
            lblSonucSayisi.Text = "0 sonuç";
            ButonlariGuncelle();
        }

        // ------------------------------------------------------------------
        // Model: eğitme ve yükleme
        // ------------------------------------------------------------------

        private async void btnModeliEgit_Click(object sender, EventArgs e)
        {
            VeriSeti veriSeti;
            try
            {
                veriSeti = VeriSeti.KlasordenYukle(_veriSetiKlasoru);
            }
            catch (Exception ex) when (ex is DirectoryNotFoundException || ex is InvalidDataException)
            {
                HataGoster("Veri seti uygun değil", ex.Message);
                return;
            }

            string soru = $"Model şu veri setiyle eğitilecek:\n{veriSeti}\n\n" +
                          "İlk eğitimde ResNet-50 ağ dosyası (~100 MB) internetten indirilir. " +
                          "Eğitim bilgisayara göre birkaç dakika sürebilir.";
            if (File.Exists(_modelYolu)) soru += "\n\nMevcut model yeni modelle değiştirilecek.";
            if (MessageBox.Show(soru + "\n\nDevam edilsin mi?", "Modeli Eğit",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            txtLog.Clear();
            var ilerleme = new Progress<string>(LogYaz);   // arka plandaki mesajlar arayüz iş parçacığına aktarılır
            IslemBasladi("Model eğitiliyor... Lütfen bekleyin, uygulamayı kapatmayın", belirsiz: true);
            try
            {
                var egitici = new ModelEgitici(_uygulamaKlasoru);
                string geciciModel = _modelYolu + ".yeni";
                EgitimSonucu sonuc = await Task.Run(() => egitici.Egit(veriSeti, geciciModel, ilerleme));

                // Eğitim başarılıysa eski modelin yerine koy (yarıda kalırsa eski model bozulmasın)
                File.Copy(geciciModel, _modelYolu, overwrite: true);
                File.Delete(geciciModel);

                ModeliYukleVeGoster(_modelYolu, sessiz: true);
                DurumGoster($"Model eğitildi — test doğruluğu %{sonuc.TestDogrulugu * 100:0.0}", Color.SeaGreen);
                MessageBox.Show(sonuc.ToString(), "Eğitim tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // TensorFlow / ağ / disk kaynaklı tüm hatalar burada yakalanır; uygulama kapanmaz.
                string mesaj = ex.InnerException?.Message ?? ex.Message;
                LogYaz("HATA: " + ex);
                HataGoster("Eğitim başarısız",
                    mesaj + "\n\nİlk eğitimde internet bağlantısı gerekir (ağ dosyası indirilir). " +
                    "Uygulamanın x64 çalıştığından ve NuGet paketlerinin geri yüklendiğinden emin olun.");
            }
            finally
            {
                IslemBitti();
            }
        }

        private void btnVeriSetiSec_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Her kategori için bir alt klasör içeren veri seti klasörünü seçin";
                dlg.SelectedPath = _veriSetiKlasoru;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _veriSetiKlasoru = dlg.SelectedPath;
                VeriSetiBilgisiniGoster();
            }
        }

        private void btnModelYukle_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "ML.NET model dosyasını seçin";
                dlg.Filter = "ML.NET modeli (*.zip)|*.zip|Tüm dosyalar (*.*)|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                ModeliYukleVeGoster(dlg.FileName, sessiz: false);
                ButonlariGuncelle();
            }
        }

        private void ModeliYukleVeGoster(string yol, bool sessiz)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _siniflandirici.ModeliYukle(yol);
                lblModelDurum.Text = $"Model yüklü: {Path.GetFileName(yol)}  ({File.GetLastWriteTime(yol):dd.MM.yyyy HH:mm})\n" +
                                     $"Kategoriler ({_siniflandirici.Kategoriler.Count}): {string.Join(", ", _siniflandirici.Kategoriler)}";
                DurumGoster("Hazır — bir görsel seçin", Color.DimGray);
                if (!sessiz) LogYaz("Model yüklendi: " + yol);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidDataException)
            {
                lblModelDurum.Text = "Model yüklenemedi. \"Modeli Eğit\" ile yeni model oluşturabilirsiniz.";
                HataGoster("Model yüklenemedi", ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void VeriSetiBilgisiniGoster()
        {
            try
            {
                var veriSeti = VeriSeti.KlasordenYukle(_veriSetiKlasoru);
                lblVeriSeti.Text = "Veri seti: " + veriSeti;
                lblVeriSeti.ForeColor = SystemColors.ControlText;
            }
            catch (Exception ex) when (ex is DirectoryNotFoundException || ex is InvalidDataException)
            {
                lblVeriSeti.Text = "Veri seti uygun değil: " + ex.Message;
                lblVeriSeti.ForeColor = Color.Firebrick;
            }
            toolTip.SetToolTip(lblVeriSeti, _veriSetiKlasoru);
        }

        // ------------------------------------------------------------------
        // Yardımcılar
        // ------------------------------------------------------------------

        private void IslemBasladi(string mesaj, bool belirsiz)
        {
            _islemSuruyor = true;
            pbIslem.Style = belirsiz ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            pbIslem.Value = 0;
            pbIslem.Visible = true;
            DurumGoster(mesaj, Color.SteelBlue);
            ButonlariGuncelle();
        }

        private void IslemBitti()
        {
            _islemSuruyor = false;
            pbIslem.Visible = false;
            ButonlariGuncelle();
        }

        private void ButonlariGuncelle()
        {
            bool serbest = !_islemSuruyor;
            btnGorselSec.Enabled = serbest;
            btnKlasorTahmin.Enabled = serbest && _siniflandirici != null && _siniflandirici.ModelYuklu;
            btnModeliEgit.Enabled = serbest;
            btnVeriSetiSec.Enabled = serbest;
            btnModelYukle.Enabled = serbest;
            btnSonuclariKaydet.Enabled = serbest && _sonuclar.Count > 0;
            btnSonuclariTemizle.Enabled = serbest && _sonuclar.Count > 0;
            lvSonuclar.Enabled = serbest;
        }

        private void DurumGoster(string mesaj, Color renk)
        {
            pnlDurum.BackColor = renk;
            lblDurum.Text = mesaj;
        }

        private void HataGoster(string baslik, string mesaj)
        {
            DurumGoster(baslik, Color.Firebrick);
            MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LogYaz(string mesaj)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {mesaj}{Environment.NewLine}");
        }
    }
}

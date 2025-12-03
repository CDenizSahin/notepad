using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace SmartNotepad
{
    public partial class MainForm : Form
    {
        // Aktif dosyanın tam yolunu saklar
        private string currentFilePath = string.Empty;

        // Kaydedilmemiş değişiklik olup olmadığını takip eder
        private bool isModified;

        // Yazdırma işlemleri için kullanılacak belge nesnesi
        private readonly PrintDocument printDocument;

        public MainForm()
        {
            InitializeComponent();

            // Yazdırma belge nesnesini hazırla ve olayı bağla
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            // Uygulama açılışında temiz bir belge ile başla
            YeniBelgeOlustur(false);

            // Varsayılan olarak açık tema kullan
            TemaUygula(false);

            // Karakter sayısını ilk değerine getir
            KarakterSayisiniGuncelle();
        }

        /// <summary>
        ///     Tema geçişlerini yöneten yardımcı metot.
        /// </summary>
        private void TemaUygula(bool koyuTema)
        {
            try
            {
                if (!koyuTema)
                {
                    BackColor = Color.White;
                    rtbEditor.BackColor = Color.White;
                    rtbEditor.ForeColor = Color.Black;
                    menuStrip1.BackColor = SystemColors.Control;
                    menuStrip1.ForeColor = Color.Black;
                    statusStrip1.BackColor = SystemColors.Control;
                    statusStrip1.ForeColor = Color.Black;
                }
                else
                {
                    Color arkaPlan = ColorTranslator.FromHtml("#1e1e1e");
                    Color yaziRengi = ColorTranslator.FromHtml("#dddddd");

                    BackColor = arkaPlan;
                    rtbEditor.BackColor = arkaPlan;
                    rtbEditor.ForeColor = yaziRengi;
                    menuStrip1.BackColor = arkaPlan;
                    menuStrip1.ForeColor = yaziRengi;
                    statusStrip1.BackColor = arkaPlan;
                    statusStrip1.ForeColor = yaziRengi;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Tema uygulanırken bir hata oluştu.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        ///     Yeni belge oluşturur ve varsa kaydetme uyarısı gösterir.
        /// </summary>
        private void YeniBelgeOlustur(bool degisiklikKontrol)
        {
            try
            {
                if (degisiklikKontrol && !KaydedilmemisDegisiklikleriKontrolEt())
                {
                    return;
                }

                rtbEditor.Clear();
                currentFilePath = string.Empty;
                isModified = false;
                Text = "SmartNotepad - Yeni Belge";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yeni belge oluşturulurken bir hata oluştu.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        ///     Kaydedilmemiş değişiklik varsa kullanıcıdan aksiyon ister.
        /// </summary>
        private bool KaydedilmemisDegisiklikleriKontrolEt()
        {
            if (!isModified)
            {
                return true;
            }

            DialogResult result = MessageBox.Show(
                "Mevcut belgede kaydedilmemiş değişiklikler var.\nKaydetmek ister misiniz?",
                "Değişiklikler Kaydedilsin mi?",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            return result switch
            {
                DialogResult.Yes => BelgeyiKaydet(false),
                DialogResult.No => true,
                _ => false
            };
        }

        /// <summary>
        ///     Dosya açma işlemini yönetir.
        /// </summary>
        private void BelgeAc()
        {
            try
            {
                if (!KaydedilmemisDegisiklikleriKontrolEt())
                {
                    return;
                }

                using OpenFileDialog ofd = new OpenFileDialog
                {
                    Filter =
                        "Metin Dosyaları (*.txt)|*.txt|RTF Dosyaları (*.rtf)|*.rtf|Tüm Dosyalar (*.*)|*.*",
                    Title = "Dosya Aç"
                };

                if (ofd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string uzanti = Path.GetExtension(ofd.FileName)?.ToLowerInvariant();
                if (uzanti == ".rtf")
                {
                    rtbEditor.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    rtbEditor.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
                }

                currentFilePath = ofd.FileName;
                isModified = false;
                Text = $"SmartNotepad - {Path.GetFileName(currentFilePath)}";
                KarakterSayisiniGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya açılırken bir hata oluştu.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        ///     Belgeyi kaydeder veya farklı kaydeder.
        /// </summary>
        private bool BelgeyiKaydet(bool farkliKaydet)
        {
            try
            {
                if (string.IsNullOrEmpty(currentFilePath) || farkliKaydet)
                {
                    using SaveFileDialog sfd = new SaveFileDialog
                    {
                        Filter =
                            "Metin Dosyaları (*.txt)|*.txt|RTF Dosyaları (*.rtf)|*.rtf|Tüm Dosyalar (*.*)|*.*",
                        Title = farkliKaydet ? "Farklı Kaydet" : "Kaydet",
                        AddExtension = true,
                        DefaultExt = "txt"
                    };

                    if (sfd.ShowDialog() != DialogResult.OK)
                    {
                        return false;
                    }

                    currentFilePath = sfd.FileName;
                }

                string uzanti = Path.GetExtension(currentFilePath)?.ToLowerInvariant();
                if (uzanti == ".rtf")
                {
                    rtbEditor.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    rtbEditor.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                }

                isModified = false;
                Text = $"SmartNotepad - {Path.GetFileName(currentFilePath)}";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken bir hata oluştu.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        ///     Yazdırma sürecini başlatır.
        /// </summary>
        private void BelgeYazdir()
        {
            try
            {
                using PrintDialog pd = new PrintDialog
                {
                    Document = printDocument,
                    AllowSelection = true,
                    AllowSomePages = true
                };

                if (pd.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yazdırma sırasında bir hata oluştu.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        ///     PrintDocument sayfa olayında metni yazdırır.
        /// </summary>
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                e.Graphics.DrawString(
                    rtbEditor.Text,
                    rtbEditor.Font,
                    Brushes.Black,
                    e.MarginBounds,
                    StringFormat.GenericTypographic);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sayfa yazdırılırken bir hata oluştu.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        ///     Karakter sayısını durum çubuğunda günceller.
        /// </summary>
        private void KarakterSayisiniGuncelle()
        {
            toolStripStatusLabelChars.Text = $"Karakter: {rtbEditor.Text.Length}";
        }

        // --------------------------------------------------------------------
        // Olay Metotları
        // --------------------------------------------------------------------

        private void rtbEditor_TextChanged(object sender, EventArgs e)
        {
            isModified = true;
            KarakterSayisiniGuncelle();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabelTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        private void menuYeni_Click(object sender, EventArgs e)
        {
            YeniBelgeOlustur(true);
        }

        private void menuAc_Click(object sender, EventArgs e)
        {
            BelgeAc();
        }

        private void menuKaydet_Click(object sender, EventArgs e)
        {
            BelgeyiKaydet(false);
        }

        private void menuFarkliKaydet_Click(object sender, EventArgs e)
        {
            BelgeyiKaydet(true);
        }

        private void menuYazdir_Click(object sender, EventArgs e)
        {
            BelgeYazdir();
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            if (KaydedilmemisDegisiklikleriKontrolEt())
            {
                Close();
            }
        }

        private void menuGeriAl_Click(object sender, EventArgs e)
        {
            try
            {
                if (rtbEditor.CanUndo)
                {
                    rtbEditor.Undo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Geri alma işlemi başarısız.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuKes_Click(object sender, EventArgs e)
        {
            try
            {
                rtbEditor.Cut();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kesme işlemi başarısız.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuKopyala_Click(object sender, EventArgs e)
        {
            try
            {
                rtbEditor.Copy();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kopyalama işlemi başarısız.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuYapistir_Click(object sender, EventArgs e)
        {
            try
            {
                rtbEditor.Paste();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yapıştırma işlemi başarısız.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuTumunuSec_Click(object sender, EventArgs e)
        {
            rtbEditor.SelectAll();
        }

        private void menuYaziTipi_Click(object sender, EventArgs e)
        {
            try
            {
                using FontDialog fd = new FontDialog
                {
                    Font = rtbEditor.Font,
                    ShowColor = false
                };

                if (fd.ShowDialog() == DialogResult.OK)
                {
                    rtbEditor.Font = fd.Font;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yazı tipi değiştirilirken hata oluştu.\n\nDetay: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuTemaAcik_Click(object sender, EventArgs e)
        {
            TemaUygula(false);
        }

        private void menuTemaKoyu_Click(object sender, EventArgs e)
        {
            TemaUygula(true);
        }

        private void menuHakkinda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("SmartNotepad\n\nBasit metin düzenleme aracı.", "Hakkında",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!KaydedilmemisDegisiklikleriKontrolEt())
            {
                e.Cancel = true;
            }
        }
    }
}


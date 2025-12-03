using System.ComponentModel;
using System.Windows.Forms;

namespace SmartNotepad
{
    partial class MainForm
    {
        /// <summary>
        ///     Tasarımcının kullandığı bileşen konteyneri.
        /// </summary>
        private IContainer components;

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuDosya;
        private ToolStripMenuItem menuYeni;
        private ToolStripMenuItem menuAc;
        private ToolStripMenuItem menuKaydet;
        private ToolStripMenuItem menuFarkliKaydet;
        private ToolStripMenuItem menuYazdir;
        private ToolStripMenuItem menuCikis;
        private ToolStripMenuItem menuDuzen;
        private ToolStripMenuItem menuGeriAl;
        private ToolStripMenuItem menuKes;
        private ToolStripMenuItem menuKopyala;
        private ToolStripMenuItem menuYapistir;
        private ToolStripMenuItem menuTumunuSec;
        private ToolStripMenuItem menuGorunum;
        private ToolStripMenuItem menuYaziTipi;
        private ToolStripMenuItem menuTema;
        private ToolStripMenuItem menuTemaAcik;
        private ToolStripMenuItem menuTemaKoyu;
        private ToolStripMenuItem menuHakkinda;
        private RichTextBox rtbEditor;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabelChars;
        private ToolStripStatusLabel toolStripStatusLabelTime;
        private Timer timerClock;

        /// <summary>
        ///     Kullanılan kaynakları serbest bırakır.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///     UI kurulumunu yapan metot.
        /// </summary>
        private void InitializeComponent()
        {
            components = new Container();
            menuStrip1 = new MenuStrip();
            menuDosya = new ToolStripMenuItem();
            menuYeni = new ToolStripMenuItem();
            menuAc = new ToolStripMenuItem();
            menuKaydet = new ToolStripMenuItem();
            menuFarkliKaydet = new ToolStripMenuItem();
            menuYazdir = new ToolStripMenuItem();
            menuCikis = new ToolStripMenuItem();
            menuDuzen = new ToolStripMenuItem();
            menuGeriAl = new ToolStripMenuItem();
            menuKes = new ToolStripMenuItem();
            menuKopyala = new ToolStripMenuItem();
            menuYapistir = new ToolStripMenuItem();
            menuTumunuSec = new ToolStripMenuItem();
            menuGorunum = new ToolStripMenuItem();
            menuYaziTipi = new ToolStripMenuItem();
            menuTema = new ToolStripMenuItem();
            menuTemaAcik = new ToolStripMenuItem();
            menuTemaKoyu = new ToolStripMenuItem();
            menuHakkinda = new ToolStripMenuItem();
            rtbEditor = new RichTextBox();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabelChars = new ToolStripStatusLabel();
            toolStripStatusLabelTime = new ToolStripStatusLabel();
            timerClock = new Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuDosya, menuDuzen, menuGorunum, menuHakkinda });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(984, 28);
            menuStrip1.TabIndex = 0;
            // 
            // menuDosya
            // 
            menuDosya.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuYeni,
                menuAc,
                menuKaydet,
                menuFarkliKaydet,
                new ToolStripSeparator(),
                menuYazdir,
                new ToolStripSeparator(),
                menuCikis
            });
            menuDosya.Name = "menuDosya";
            menuDosya.Size = new System.Drawing.Size(65, 24);
            menuDosya.Text = "Dosya";
            // 
            // menuYeni
            // 
            menuYeni.Name = "menuYeni";
            menuYeni.ShortcutKeys = Keys.Control | Keys.N;
            menuYeni.Size = new System.Drawing.Size(225, 26);
            menuYeni.Text = "Yeni";
            menuYeni.Click += menuYeni_Click;
            // 
            // menuAc
            // 
            menuAc.Name = "menuAc";
            menuAc.ShortcutKeys = Keys.Control | Keys.O;
            menuAc.Size = new System.Drawing.Size(225, 26);
            menuAc.Text = "Aç";
            menuAc.Click += menuAc_Click;
            // 
            // menuKaydet
            // 
            menuKaydet.Name = "menuKaydet";
            menuKaydet.ShortcutKeys = Keys.Control | Keys.S;
            menuKaydet.Size = new System.Drawing.Size(225, 26);
            menuKaydet.Text = "Kaydet";
            menuKaydet.Click += menuKaydet_Click;
            // 
            // menuFarkliKaydet
            // 
            menuFarkliKaydet.Name = "menuFarkliKaydet";
            menuFarkliKaydet.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            menuFarkliKaydet.Size = new System.Drawing.Size(225, 26);
            menuFarkliKaydet.Text = "Farklı Kaydet";
            menuFarkliKaydet.Click += menuFarkliKaydet_Click;
            // 
            // menuYazdir
            // 
            menuYazdir.Name = "menuYazdir";
            menuYazdir.ShortcutKeys = Keys.Control | Keys.P;
            menuYazdir.Size = new System.Drawing.Size(225, 26);
            menuYazdir.Text = "Yazdır";
            menuYazdir.Click += menuYazdir_Click;
            // 
            // menuCikis
            // 
            menuCikis.Name = "menuCikis";
            menuCikis.Size = new System.Drawing.Size(225, 26);
            menuCikis.Text = "Çıkış";
            menuCikis.Click += menuCikis_Click;
            // 
            // menuDuzen
            // 
            menuDuzen.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuGeriAl,
                new ToolStripSeparator(),
                menuKes,
                menuKopyala,
                menuYapistir,
                new ToolStripSeparator(),
                menuTumunuSec
            });
            menuDuzen.Name = "menuDuzen";
            menuDuzen.Size = new System.Drawing.Size(66, 24);
            menuDuzen.Text = "Düzen";
            // 
            // menuGeriAl
            // 
            menuGeriAl.Name = "menuGeriAl";
            menuGeriAl.ShortcutKeys = Keys.Control | Keys.Z;
            menuGeriAl.Size = new System.Drawing.Size(220, 26);
            menuGeriAl.Text = "Geri Al";
            menuGeriAl.Click += menuGeriAl_Click;
            // 
            // menuKes
            // 
            menuKes.Name = "menuKes";
            menuKes.ShortcutKeys = Keys.Control | Keys.X;
            menuKes.Size = new System.Drawing.Size(220, 26);
            menuKes.Text = "Kes";
            menuKes.Click += menuKes_Click;
            // 
            // menuKopyala
            // 
            menuKopyala.Name = "menuKopyala";
            menuKopyala.ShortcutKeys = Keys.Control | Keys.C;
            menuKopyala.Size = new System.Drawing.Size(220, 26);
            menuKopyala.Text = "Kopyala";
            menuKopyala.Click += menuKopyala_Click;
            // 
            // menuYapistir
            // 
            menuYapistir.Name = "menuYapistir";
            menuYapistir.ShortcutKeys = Keys.Control | Keys.V;
            menuYapistir.Size = new System.Drawing.Size(220, 26);
            menuYapistir.Text = "Yapıştır";
            menuYapistir.Click += menuYapistir_Click;
            // 
            // menuTumunuSec
            // 
            menuTumunuSec.Name = "menuTumunuSec";
            menuTumunuSec.ShortcutKeys = Keys.Control | Keys.A;
            menuTumunuSec.Size = new System.Drawing.Size(220, 26);
            menuTumunuSec.Text = "Tümünü Seç";
            menuTumunuSec.Click += menuTumunuSec_Click;
            // 
            // menuGorunum
            // 
            menuGorunum.DropDownItems.AddRange(new ToolStripItem[] { menuYaziTipi, menuTema });
            menuGorunum.Name = "menuGorunum";
            menuGorunum.Size = new System.Drawing.Size(84, 24);
            menuGorunum.Text = "Görünüm";
            // 
            // menuYaziTipi
            // 
            menuYaziTipi.Name = "menuYaziTipi";
            menuYaziTipi.Size = new System.Drawing.Size(150, 26);
            menuYaziTipi.Text = "Yazı Tipi";
            menuYaziTipi.Click += menuYaziTipi_Click;
            // 
            // menuTema
            // 
            menuTema.DropDownItems.AddRange(new ToolStripItem[] { menuTemaAcik, menuTemaKoyu });
            menuTema.Name = "menuTema";
            menuTema.Size = new System.Drawing.Size(150, 26);
            menuTema.Text = "Tema";
            // 
            // menuTemaAcik
            // 
            menuTemaAcik.Name = "menuTemaAcik";
            menuTemaAcik.Size = new System.Drawing.Size(122, 26);
            menuTemaAcik.Text = "Açık";
            menuTemaAcik.Click += menuTemaAcik_Click;
            // 
            // menuTemaKoyu
            // 
            menuTemaKoyu.Name = "menuTemaKoyu";
            menuTemaKoyu.Size = new System.Drawing.Size(122, 26);
            menuTemaKoyu.Text = "Koyu";
            menuTemaKoyu.Click += menuTemaKoyu_Click;
            // 
            // menuHakkinda
            // 
            menuHakkinda.Name = "menuHakkinda";
            menuHakkinda.Size = new System.Drawing.Size(82, 24);
            menuHakkinda.Text = "Hakkında";
            menuHakkinda.Click += menuHakkinda_Click;
            // 
            // rtbEditor
            // 
            rtbEditor.AcceptsTab = true;
            rtbEditor.Dock = DockStyle.Fill;
            rtbEditor.Location = new System.Drawing.Point(0, 28);
            rtbEditor.Name = "rtbEditor";
            rtbEditor.Size = new System.Drawing.Size(984, 611);
            rtbEditor.TabIndex = 1;
            rtbEditor.Text = "";
            rtbEditor.WordWrap = true;
            rtbEditor.TextChanged += rtbEditor_TextChanged;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelChars, toolStripStatusLabelTime });
            statusStrip1.Location = new System.Drawing.Point(0, 639);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(984, 26);
            statusStrip1.TabIndex = 2;
            // 
            // toolStripStatusLabelChars
            // 
            toolStripStatusLabelChars.Name = "toolStripStatusLabelChars";
            toolStripStatusLabelChars.Size = new System.Drawing.Size(87, 20);
            toolStripStatusLabelChars.Text = "Karakter: 0";
            // 
            // toolStripStatusLabelTime
            // 
            toolStripStatusLabelTime.Name = "toolStripStatusLabelTime";
            toolStripStatusLabelTime.Size = new System.Drawing.Size(882, 20);
            toolStripStatusLabelTime.Spring = true;
            toolStripStatusLabelTime.Text = "Tarih - Saat";
            toolStripStatusLabelTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerClock
            // 
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(984, 665);
            Controls.Add(rtbEditor);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "SmartNotepad";
            FormClosing += MainForm_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}


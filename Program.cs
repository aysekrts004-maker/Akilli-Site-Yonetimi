using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AkilliSiteYonetimi
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }

    public class Kullanici
    {
        public string AdSoyad { get; set; }
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
    }

    public class Daire
    {
        public string Blok { get; set; }
        public int DaireNo { get; set; }
        public string SakinAdi { get; set; }
        public string Telefon { get; set; }
        public string Durum { get; set; }
    }

    public class Aidat
    {
        public int Id { get; set; }
        public string DaireBilgisi { get; set; }
        public string SakinAdi { get; set; }
        public string Donem { get; set; }
        public decimal Tutar { get; set; }
        public string OdemeDurumu { get; set; }
    }

    public class ArizaTalep
    {
        public int Id { get; set; }
        public string DaireBilgisi { get; set; }
        public string Konu { get; set; }
        public string Aciklama { get; set; }
        public string Durum { get; set; }
    }

    public class Duyuru
    {
        public string Tarih { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
    }

    public static class VeriDeposu
    {
        public static List<Kullanici> Kullanicilar = new List<Kullanici>
        {
            new Kullanici { AdSoyad = "Sistem Yöneticisi", KullaniciAdi = "admin", Sifre = "1234" }
        };

        public static List<Daire> Daireler = new List<Daire>
        {
            new Daire { Blok = "A Blok", DaireNo = 1, SakinAdi = "Ahmet Yılmaz", Telefon = "0532 111 2233", Durum = "Ev Sahibi" },
            new Daire { Blok = "A Blok", DaireNo = 2, SakinAdi = "Ayşe Kaya", Telefon = "0533 222 3344", Durum = "Kiracı" },
            new Daire { Blok = "B Blok", DaireNo = 5, SakinAdi = "Mehmet Demir", Telefon = "0544 333 4455", Durum = "Ev Sahibi" },
            new Daire { Blok = "B Blok", DaireNo = 8, SakinAdi = "Zeynep Çelik", Telefon = "0555 444 5566", Durum = "Kiracı" }
        };

        public static List<Aidat> Aidatlar = new List<Aidat>
        {
            new Aidat { Id = 1, DaireBilgisi = "A Blok - No:1", SakinAdi = "Ahmet Yılmaz", Donem = "Aralık 2026", Tutar = 1250, OdemeDurumu = "Ödendi" },
            new Aidat { Id = 2, DaireBilgisi = "A Blok - No:2", SakinAdi = "Ayşe Kaya", Donem = "Aralık 2026", Tutar = 1250, OdemeDurumu = "Ödenmedi" },
            new Aidat { Id = 3, DaireBilgisi = "B Blok - No:5", SakinAdi = "Mehmet Demir", Donem = "Aralık 2026", Tutar = 1400, OdemeDurumu = "Ödenmedi" },
            new Aidat { Id = 4, DaireBilgisi = "B Blok - No:8", SakinAdi = "Zeynep Çelik", Donem = "Aralık 2026", Tutar = 1400, OdemeDurumu = "Ödendi" }
        };

        public static List<ArizaTalep> Arizalar = new List<ArizaTalep>
        {
            new ArizaTalep { Id = 101, DaireBilgisi = "A Blok - No:2", Konu = "Asansör Arızası", Aciklama = "A Blok asansörü 3. katta ses yapıyor.", Durum = "İşlemde" },
            new ArizaTalep { Id = 102, DaireBilgisi = "B Blok - No:5", Konu = "Su Sızıntısı", Aciklama = "Banyo tavanından su damlıyor.", Durum = "Bekliyor" }
        };

        public static List<Duyuru> Duyurular = new List<Duyuru>
        {
            new Duyuru { Tarih = "01.12.2026", Baslik = "Kış Bakımı ve Kombi Kontrolü", Icerik = "Sayın sakinlerimiz, bu hafta sonu merkezi sistem kazan bakımı yapılacaktır." },
            new Duyuru { Tarih = "28.11.2026", Baslik = "Otopark Çizgi Yenileme", Icerik = "Kapalı otopark çizgileri yenileneceğinden araçların belirtilen alanlara çekilmesi rica olunur." }
        };
    }

    public class LoginForm : Form
    {
        private TextBox txtKullanici, txtSifre;

        public LoginForm()
        {
            this.Text = "Akıllı Site Yönetimi - Giriş";
            this.Size = new Size(430, 390);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 45); // Koyu Gri

            Label lblBaslik = new Label
            {
                Text = "AKILLI SİTE YÖNETİMİ",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 75
            };

            Label lblUser = new Label { Text = "Kullanıcı Adı:", ForeColor = Color.LightGray, Location = new Point(65, 90), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtKullanici = new TextBox { Text = "admin", Location = new Point(65, 115), Width = 285, Font = new Font("Segoe UI", 11), BackColor = Color.FromArgb(64, 64, 64), ForeColor = Color.White };

            Label lblPass = new Label { Text = "Şifre:", ForeColor = Color.LightGray, Location = new Point(65, 155), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSifre = new TextBox { Text = "1234", PasswordChar = '*', Location = new Point(65, 180), Width = 285, Font = new Font("Segoe UI", 11), BackColor = Color.FromArgb(64, 64, 64), ForeColor = Color.White };

            Button btnGiris = new Button
            {
                Text = "SİSTEME GİRİŞ YAP",
                Location = new Point(65, 230),
                Width = 285,
                Height = 40,
                BackColor = Color.FromArgb(90, 90, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGiris.Click += BtnGiris_Click;

            Button btnUyeOl = new Button
            {
                Text = "Hesabın yok mu? Yeni Üye Ol",
                Location = new Point(65, 282),
                Width = 285,
                Height = 35,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnUyeOl.Click += (s, e) =>
            {
                using (KayitForm kayitForm = new KayitForm())
                {
                    if (kayitForm.ShowDialog() == DialogResult.OK)
                    {
                        txtKullanici.Text = kayitForm.KayitliKullaniciAdi;
                        txtSifre.Text = "";
                    }
                }
            };

            this.Controls.AddRange(new Control[] { lblBaslik, lblUser, txtKullanici, lblPass, txtSifre, btnGiris, btnUyeOl });
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            var kullanici = VeriDeposu.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == txtKullanici.Text.Trim() && u.Sifre == txtSifre.Text);
            if (kullanici != null)
            {
                AnaPanelForm anaForm = new AnaPanelForm(kullanici.AdSoyad);
                anaForm.FormClosed += (s, args) => this.Close();
                anaForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre! (Varsayılan: admin / 1234)", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    public class KayitForm : Form
    {
        public string KayitliKullaniciAdi { get; private set; }
        private TextBox txtAdSoyad, txtYeniKullanici, txtYeniSifre;

        public KayitForm()
        {
            this.Text = "Yeni Yönetici / Sakin Kaydı";
            this.Size = new Size(400, 360);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(50, 50, 50);

            Label lblBaslik = new Label { Text = "YENİ ÜYE KAYDI", ForeColor = Color.White, Font = new Font("Segoe UI", 13, FontStyle.Bold), Dock = DockStyle.Top, Height = 55, TextAlign = ContentAlignment.MiddleCenter };

            Label lblAd = new Label { Text = "Ad Soyad:", ForeColor = Color.LightGray, Location = new Point(50, 65), AutoSize = true };
            txtAdSoyad = new TextBox { Location = new Point(50, 88), Width = 280, BackColor = Color.FromArgb(70, 70, 70), ForeColor = Color.White };

            Label lblKul = new Label { Text = "Kullanıcı Adı:", ForeColor = Color.LightGray, Location = new Point(50, 125), AutoSize = true };
            txtYeniKullanici = new TextBox { Location = new Point(50, 148), Width = 280, BackColor = Color.FromArgb(70, 70, 70), ForeColor = Color.White };

            Label lblSif = new Label { Text = "Şifre:", ForeColor = Color.LightGray, Location = new Point(50, 185), AutoSize = true };
            txtYeniSifre = new TextBox { PasswordChar = '*', Location = new Point(50, 208), Width = 280, BackColor = Color.FromArgb(70, 70, 70), ForeColor = Color.White };

            Button btnKaydet = new Button
            {
                Text = "KAYDI TAMAMLA",
                Location = new Point(50, 255),
                Width = 280,
                Height = 38,
                BackColor = Color.FromArgb(90, 90, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtYeniKullanici.Text) || string.IsNullOrWhiteSpace(txtYeniSifre.Text))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (VeriDeposu.Kullanicilar.Any(u => u.KullaniciAdi == txtYeniKullanici.Text.Trim()))
                {
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                VeriDeposu.Kullanicilar.Add(new Kullanici
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    KullaniciAdi = txtYeniKullanici.Text.Trim(),
                    Sifre = txtYeniSifre.Text
                });

                KayitliKullaniciAdi = txtYeniKullanici.Text.Trim();
                MessageBox.Show("Üyelik kaydınız başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { lblBaslik, lblAd, txtAdSoyad, lblKul, txtYeniKullanici, lblSif, txtYeniSifre, btnKaydet });
        }
    }

    public class AnaPanelForm : Form
    {
        private Panel pnlIcerik;
        private Label lblSayfaBaslik;

        public AnaPanelForm(string aktifKullaniciAd)
        {
            this.Text = "Akıllı Apartman ve Site Yönetim Sistemi";
            this.Size = new Size(1100, 680);
            this.MinimumSize = new Size(950, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(230, 230, 230);

            Panel pnlMenu = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = Color.FromArgb(35, 35, 35) };
            Label lblLogo = new Label
            {
                Text = "🏢 AKILLI SİTE\nYÖNETİM PANELİ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 95
            };
            pnlMenu.Controls.Add(lblLogo);

            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(245, 245, 245) };
            lblSayfaBaslik = new Label
            {
                Text = "Genel Bakış",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                Location = new Point(20, 16),
                AutoSize = true
            };

            Label lblKullaniciBilgi = new Label
            {
                Text = $"👤 Hoş geldin, {aktifKullaniciAd}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 90, 90),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(620, 20),
                AutoSize = true
            };
            pnlUst.Controls.AddRange(new Control[] { lblSayfaBaslik, lblKullaniciBilgi });

            pnlIcerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            Button btnDashboard = MenuButonuOlustur("📊  Genel Bakış (Özet)", 110);
            Button btnDaireler = MenuButonuOlustur("🏠  Daire & Sakin Yönetimi", 165);
            Button btnAidat = MenuButonuOlustur("💳  Aidat & Finans Takibi", 220);
            Button btnArizaDuyuru = MenuButonuOlustur("🛠️  Arıza & Duyuru Merkezi", 275);

            Button btnCikis = MenuButonuOlustur("🚪  Güvenli Çıkış", 560);
            btnCikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCikis.BackColor = Color.FromArgb(70, 70, 70);

            btnDashboard.Click += (s, e) => SayfaYukle("Genel Bakış & Akıllı Bina Durumu", DashboardArayuzuOlustur());
            btnDaireler.Click += (s, e) => SayfaYukle("Daire ve Site Sakinleri Yönetimi", DaireYonetimiArayuzuOlustur());
            btnAidat.Click += (s, e) => SayfaYukle("Aidat Tahsilat ve Finans Takibi", AidatTakipArayuzuOlustur());
            btnArizaDuyuru.Click += (s, e) => SayfaYukle("Arıza Talepleri ve Site Duyuruları", ArizaDuyuruArayuzuOlustur());
            btnCikis.Click += (s, e) => Application.Restart();

            pnlMenu.Controls.AddRange(new Control[] { btnDashboard, btnDaireler, btnAidat, btnArizaDuyuru, btnCikis });

            this.Controls.Add(pnlIcerik);
            this.Controls.Add(pnlUst);
            this.Controls.Add(pnlMenu);

            SayfaYukle("Genel Bakış & Akıllı Bina Durumu", DashboardArayuzuOlustur());
        }

        private Button MenuButonuOlustur(string metin, int top)
        {
            Button btn = new Button
            {
                Text = metin,
                Location = new Point(12, top),
                Width = 216,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(235, 235, 235),
                BackColor = Color.FromArgb(55, 55, 55),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void SayfaYukle(string baslik, Control icerik)
        {
            lblSayfaBaslik.Text = baslik;
            pnlIcerik.Controls.Clear();
            icerik.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(icerik);
        }

        private Panel DashboardArayuzuOlustur()
        {
            Panel panel = new Panel();

            decimal toplananAidat = VeriDeposu.Aidatlar.Where(x => x.OdemeDurumu == "Ödendi").Sum(x => x.Tutar);
            decimal bekleyenAidat = VeriDeposu.Aidatlar.Where(x => x.OdemeDurumu == "Ödenmedi").Sum(x => x.Tutar);
            int aktifAriza = VeriDeposu.Arizalar.Count(x => x.Durum != "Çözüldü");

            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                Location = new Point(0, 0),
                Size = new Size(panel.Width, 110),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            for (int i = 0; i < 4; i++) tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            tblKartlar.Controls.Add(KartOlustur("Toplam Daire", VeriDeposu.Daireler.Count + " Daire", Color.FromArgb(65, 65, 65)), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("Toplanan Aidat", toplananAidat.ToString("C0"), Color.FromArgb(80, 80, 80)), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("Bekleyen Alacak", bekleyenAidat.ToString("C0"), Color.FromArgb(100, 100, 100)), 2, 0);
            tblKartlar.Controls.Add(KartOlustur("Açık Arıza Talebi", aktifAriza + " Adet", Color.FromArgb(50, 50, 50)), 3, 0);

            GroupBox grpAkilli = new GroupBox
            {
                Text = "Akıllı Bina & Otomasyon Kontrolleri (IoT)",
                Location = new Point(0, 125),
                Size = new Size(panel.Width, 150),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            CheckBox chkOtopark = new CheckBox { Text = "Otomatik Plaka Tanıma Sistemi (Aktif)", Checked = true, Location = new Point(20, 35), AutoSize = true, Font = new Font("Segoe UI", 10) };
            CheckBox chkAydinlatma = new CheckBox { Text = "Bahçe ve Blok Sensörlü Aydınlatma (Aktif)", Checked = true, Location = new Point(20, 70), AutoSize = true, Font = new Font("Segoe UI", 10) };
            CheckBox chkKamera = new CheckBox { Text = "7/24 Güvenlik Kamera Kaydı (Aktif)", Checked = true, Location = new Point(20, 105), AutoSize = true, Font = new Font("Segoe UI", 10) };

            Button btnKapiAc = new Button
            {
                Text = "🔓 Ana Giriş Kapısını Aç",
                Location = new Point(panel.Width - 310, 35),
                Size = new Size(280, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKapiAc.Click += (s, e) => MessageBox.Show("Site ana giriş kapısı uzaktan açıldı!", "Akıllı Sistem", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Button btnBariyerAc = new Button
            {
                Text = "🚗 Otopark Bariyerini Kaldır",
                Location = new Point(panel.Width - 310, 88),
                Size = new Size(280, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(90, 90, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBariyerAc.Click += (s, e) => MessageBox.Show("Otopark bariyeri açıldı, geçiş bekleniyor.", "Akıllı Sistem", MessageBoxButtons.OK, MessageBoxIcon.Information);

            grpAkilli.Controls.AddRange(new Control[] { chkOtopark, chkAydinlatma, chkKamera, btnKapiAc, btnBariyerAc });

            Label lblSonDuyuru = new Label { Text = "Son Yayınlanan Site Duyuruları", Location = new Point(0, 290), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(40, 40, 40), AutoSize = true };
            DataGridView dgvDuyuru = GridStiliUygula(new DataGridView
            {
                Location = new Point(0, 320),
                Size = new Size(panel.Width, panel.Height - 325),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                DataSource = VeriDeposu.Duyurular.ToList()
            });

            panel.Controls.AddRange(new Control[] { tblKartlar, grpAkilli, lblSonDuyuru, dgvDuyuru });
            return panel;
        }

        private Panel KartOlustur(string baslik, string deger, Color renk)
        {
            Panel kart = new Panel { Dock = DockStyle.Fill, Margin = new Padding(4), BackColor = renk };
            Label lblBaslik = new Label { Text = baslik, ForeColor = Color.LightGray, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(14, 15), AutoSize = true };
            Label lblDeger = new Label { Text = deger, ForeColor = Color.White, Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(14, 48), AutoSize = true };
            kart.Controls.AddRange(new Control[] { lblBaslik, lblDeger });
            return kart;
        }

        private Panel DaireYonetimiArayuzuOlustur()
        {
            Panel panel = new Panel();

            GroupBox grpEkle = new GroupBox
            {
                Text = "Yeni Sakin / Daire Kaydı",
                Location = new Point(0, 0),
                Size = new Size(panel.Width, 105),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            ComboBox cmbBlok = new ComboBox { Location = new Point(15, 42), Width = 95, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbBlok.Items.AddRange(new string[] { "A Blok", "B Blok", "C Blok" });
            cmbBlok.SelectedIndex = 0;

            TextBox txtNo = new TextBox { Location = new Point(120, 42), Width = 60, Text = "10", Font = new Font("Segoe UI", 10) };
            TextBox txtAd = new TextBox { Location = new Point(190, 42), Width = 180, Text = "Yeni Sakin Adı", Font = new Font("Segoe UI", 10) };
            TextBox txtTel = new TextBox { Location = new Point(380, 42), Width = 135, Text = "0500 000 0000", Font = new Font("Segoe UI", 10) };
            ComboBox cmbDurum = new ComboBox { Location = new Point(525, 42), Width = 105, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbDurum.Items.AddRange(new string[] { "Ev Sahibi", "Kiracı" });
            cmbDurum.SelectedIndex = 0;

            Button btnEkle = new Button
            {
                Text = "+ Ekle",
                Location = new Point(panel.Width - 135, 40),
                Size = new Size(120, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            DataGridView dgvDaireler = GridStiliUygula(new DataGridView
            {
                Location = new Point(0, 120),
                Size = new Size(panel.Width, panel.Height - 125),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                DataSource = VeriDeposu.Daireler.ToList()
            });

            btnEkle.Click += (s, e) =>
            {
                if (int.TryParse(txtNo.Text, out int daireNo) && !string.IsNullOrWhiteSpace(txtAd.Text))
                {
                    VeriDeposu.Daireler.Add(new Daire
                    {
                        Blok = cmbBlok.SelectedItem.ToString(),
                        DaireNo = daireNo,
                        SakinAdi = txtAd.Text,
                        Telefon = txtTel.Text,
                        Durum = cmbDurum.SelectedItem.ToString()
                    });
                    dgvDaireler.DataSource = null;
                    dgvDaireler.DataSource = VeriDeposu.Daireler.ToList();
                    MessageBox.Show("Daire sakini başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Lütfen geçerli bir daire numarası ve isim giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            grpEkle.Controls.AddRange(new Control[] { cmbBlok, txtNo, txtAd, txtTel, cmbDurum, btnEkle });
            panel.Controls.AddRange(new Control[] { grpEkle, dgvDaireler });
            return panel;
        }

        private Panel AidatTakipArayuzuOlustur()
        {
            Panel panel = new Panel();

            DataGridView dgvAidat = GridStiliUygula(new DataGridView
            {
                Location = new Point(0, 0),
                Size = new Size(panel.Width, panel.Height - 65),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                DataSource = VeriDeposu.Aidatlar.ToList()
            });

            Button btnOde = new Button
            {
                Text = "✔ Seçili Aidatı 'Ödendi' Olarak İşaretle",
                Location = new Point(0, panel.Height - 50),
                Size = new Size(330, 45),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnOde.Click += (s, e) =>
            {
                if (dgvAidat.SelectedRows.Count > 0)
                {
                    int seciliId = (int)dgvAidat.SelectedRows[0].Cells["Id"].Value;
                    var aidat = VeriDeposu.Aidatlar.FirstOrDefault(x => x.Id == seciliId);
                    if (aidat != null)
                    {
                        aidat.OdemeDurumu = "Ödendi";
                        dgvAidat.DataSource = null;
                        dgvAidat.DataSource = VeriDeposu.Aidatlar.ToList();
                        MessageBox.Show($"{aidat.SakinAdi} adlı sakinin aidat ödemesi alındı.", "Tahsilat Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            };

            panel.Controls.AddRange(new Control[] { dgvAidat, btnOde });
            return panel;
        }

        private Panel ArizaDuyuruArayuzuOlustur()
        {
            Panel panel = new Panel();

            Label lblAriza = new Label { Text = "Gelen Arıza & Bakım Talepleri", Location = new Point(0, 0), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(40, 40, 40), AutoSize = true };
            DataGridView dgvAriza = GridStiliUygula(new DataGridView
            {
                Location = new Point(0, 30),
                Size = new Size(panel.Width, panel.Height - 315),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                DataSource = VeriDeposu.Arizalar.ToList()
            });

            Button btnCozuldu = new Button
            {
                Text = "✔ Seçili Arızayı 'Çözüldü' Yap",
                Location = new Point(0, panel.Height - 275),
                Size = new Size(250, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(85, 85, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnCozuldu.Click += (s, e) =>
            {
                if (dgvAriza.SelectedRows.Count > 0)
                {
                    int id = (int)dgvAriza.SelectedRows[0].Cells["Id"].Value;
                    var ariza = VeriDeposu.Arizalar.FirstOrDefault(x => x.Id == id);
                    if (ariza != null)
                    {
                        ariza.Durum = "Çözüldü";
                        dgvAriza.DataSource = null;
                        dgvAriza.DataSource = VeriDeposu.Arizalar.ToList();
                        MessageBox.Show("Arıza durumu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            };

            GroupBox grpDuyuru = new GroupBox
            {
                Text = "Site Sakinlerine Yeni Duyuru Yayınla",
                Location = new Point(0, panel.Height - 225),
                Size = new Size(panel.Width, 220),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            TextBox txtBaslik = new TextBox
            {
                Location = new Point(15, 38),
                Width = panel.Width - 30,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Text = "Duyuru Başlığı (Örn: Su Kesintisi Hakkında)",
                Font = new Font("Segoe UI", 10)
            };

            TextBox txtIcerik = new TextBox
            {
                Location = new Point(15, 75),
                Width = panel.Width - 30,
                Height = 80,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Multiline = true,
                Text = "Duyuru detaylarını buraya yazınız...",
                Font = new Font("Segoe UI", 10)
            };

            Button btnYayinla = new Button
            {
                Text = "📢 Duyuruyu Yayınla",
                Location = new Point(15, 165),
                Size = new Size(210, 40),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnYayinla.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(txtBaslik.Text))
                {
                    VeriDeposu.Duyurular.Insert(0, new Duyuru
                    {
                        Tarih = DateTime.Now.ToString("dd.MM.yyyy"),
                        Baslik = txtBaslik.Text,
                        Icerik = txtIcerik.Text
                    });
                    MessageBox.Show("Duyuru yayınlandı! 'Genel Bakış' ekranında görüntüleyebilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            grpDuyuru.Controls.AddRange(new Control[] { txtBaslik, txtIcerik, btnYayinla });
            panel.Controls.AddRange(new Control[] { lblAriza, dgvAriza, btnCozuldu, grpDuyuru });
            return panel;
        }

        private DataGridView GridStiliUygula(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(70, 70, 70);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(120, 120, 120);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgv.RowTemplate.Height = 30;
            return dgv;
        }
    }
}
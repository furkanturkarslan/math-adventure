using System;
using System.IO;
using System.Windows.Forms;

namespace MatematikMacerasi
{
    public partial class MainMenuForm : Form
    {
        private FormResizer _formResizer;
        private const string kayitDosyasiAdi = "kayit.dat";

        public MainMenuForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            _formResizer = new FormResizer(this);
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void btnYeniOyun_Click(object sender, EventArgs e)
        {
            // Eğer eski bir kayıt varsa, yeni oyuna başlarken onu silelim.
            if (File.Exists(kayitDosyasiAdi))
            {
                File.Delete(kayitDosyasiAdi);
            }

            // Oyun formunu oluştur ve 1. seviyeden başlat.
            Form1 oyunFormu = new Form1(1); // 1. seviye için
            this.Hide(); // Ana menüyü gizle
            oyunFormu.ShowDialog(); // Oyun formunu göster ve kapanmasını bekle
            this.Show(); // Oyun formu kapanınca ana menüyü tekrar göster
            MainMenuForm_Load(null, null); // "Devam Et" butonunun durumunu güncelle
        }

        private void btnDevamEt_Click(object sender, EventArgs e)
        {
            int kayitliSeviye = 1;
            try
            {
                string seviyeStr = File.ReadAllText(kayitDosyasiAdi);
                kayitliSeviye = Convert.ToInt32(seviyeStr);
            }
            catch { /* Hata olursa 1'den başlar */ }

            Form1 oyunFormu = new Form1(kayitliSeviye);
            this.Hide();
            oyunFormu.ShowDialog();
            this.Show();
            MainMenuForm_Load(null, null);
        }
        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            AyarlarForm ayarlarEkrani = new AyarlarForm();
            ayarlarEkrani.ShowDialog(); // Ayarlar formunu aç ve kapanmasını bekle

            // Ayarlar ekranından dönüldüğünde, kullanıcı bir seviye kilidi açmış olabilir.
            // Bu yüzden "Devam Et" butonunun durumunu yeniden kontrol etmeliyiz.
            MainMenuForm_Load(null, null);
        }
    }
}
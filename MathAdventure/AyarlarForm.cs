using System;
using System.IO;
using System.Windows.Forms;

namespace MatematikMacerasi
{
    public partial class AyarlarForm : Form
    {
        private FormResizer _formResizer;

        private const string kayitDosyasiAdi = "kayit.dat";

        public AyarlarForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;// Titremeyi önlemek için
            _formResizer = new FormResizer(this);
        }

        private void AyarlarForm_Load(object sender, EventArgs e)
        {
            // Form açıldığında, kayıtlı ayarları yükle ve CheckBox'ları işaretle
            AyarlarYoneticisi.AyarlariYukle();
            chkTpl.Checked = AyarlarYoneticisi.ToplamaAktif;
            chkCkr.Checked = AyarlarYoneticisi.CikarmaAktif;
            chkCrp.Checked = AyarlarYoneticisi.CarpmaAktif;
            chkBlm.Checked = AyarlarYoneticisi.BolmeAktif;
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            // İşlem ayarlarını kaydet
            AyarlarYoneticisi.ToplamaAktif = chkTpl.Checked;
            AyarlarYoneticisi.CikarmaAktif = chkCkr.Checked;
            AyarlarYoneticisi.CarpmaAktif = chkCrp.Checked;
            AyarlarYoneticisi.BolmeAktif = chkBlm.Checked;
            AyarlarYoneticisi.AyarlariKaydet();

            AyarlarYoneticisi.AyarlarUygulandi = true;//Oyuncu ayarları özelleştirirse Form1'e bildiriyoruz

            // Hile kodunu kontrol et (eğer girilmişse)
            if (!string.IsNullOrWhiteSpace(txtHileKodu.Text))
            {
                HileKodunuUygula();
            }

            MessageBox.Show("Ayarlar kaydedildi!", "Başarılı");
            this.Close();
        }

        private void HileKodunuUygula()
        {
            string hileKodu = txtHileKodu.Text.ToUpper();
            switch (hileKodu)
            {
                case "SEVIYE2": SeviyeKilidiniAc(2); break;
                case "SEVIYE3": SeviyeKilidiniAc(3); break;
                case "SEVIYE4": SeviyeKilidiniAc(4); break;
                case "SEVIYE5": SeviyeKilidiniAc(5); break;
                case "ALL": SeviyeKilidiniAc(6); break;
                default: MessageBox.Show("Geçersiz hile kodu!", "Hata"); break;
            }
        }

        private void SeviyeKilidiniAc(int seviye)
        {
            try
            {
                File.WriteAllText(kayitDosyasiAdi, seviye.ToString());
                MessageBox.Show($"Seviye {seviye} kilidi açıldı! Ana menüden 'DEVAM ET' ile başlayabilirsiniz.", "Hile Başarılı!");
            }
            catch {}//Hata durumunda bir şey yapma
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
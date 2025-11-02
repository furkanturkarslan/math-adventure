using MatematikMacerası.Properties;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MatematikMacerasi
{
    public partial class Form1 : Form
    {
        private FormResizer _formResizer;
        Random rastgele = new Random();
        List<Soru> tumSorular; List<Soru> pasGecilenSorular; Soru mevcutSoru;
        int mevcutSeviye, mevcutSoruIndex, dogruSayisi, yanlisSayisi;
        const int TOPLAM_SORU_SAYISI = 20;
        int toplamSure, kalanSure, seviyePuani, toplamOyunPuani;
        private const string kayitDosyasiAdi = "kayit.dat";
        private List<SkorEntry> skorListesi;
        private const string skorDosyaAdi = "skorlar.json";

        public Form1(int baslangicSeviyesi)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            _formResizer = new FormResizer(this);
            mevcutSeviye = baslangicSeviyesi;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AyarlarYoneticisi.Reset();
            SkorlariYukle();
            OyunuBaslat(mevcutSeviye);
        }

        void OyunuBaslat(int seviye)
        {
            timerSeviye.Stop();
            mevcutSeviye = seviye; dogruSayisi = 0; yanlisSayisi = 0; mevcutSoruIndex = 0; seviyePuani = 0;
            tumSorular = new List<Soru>(); pasGecilenSorular = new List<Soru>();
            if (seviye == 1) { toplamOyunPuani = 0; }

            YildizlariSifirla();

            List<string> aktifIslemler = new List<string>();

            // Eğer oyuncu ayarlardan özel bir seçim yaptıysa, onun seçimlerini kullan.
            if (AyarlarYoneticisi.AyarlarUygulandi)
            {
                if (AyarlarYoneticisi.ToplamaAktif) aktifIslemler.Add("+");
                if (AyarlarYoneticisi.CikarmaAktif) aktifIslemler.Add("-");
                if (AyarlarYoneticisi.CarpmaAktif) aktifIslemler.Add("*");
                if (AyarlarYoneticisi.BolmeAktif) aktifIslemler.Add("/");
            }
            // Eğer ayarlar hiç değiştirilmediyse, seviyeye göre işlem ata
            else
            {
                switch (seviye)
                {
                    case 1:
                        aktifIslemler.Add("+");
                        break;
                    case 2:
                        aktifIslemler.Add("+");
                        aktifIslemler.Add("-");
                        break;
                    case 3:
                    case 4:
                        aktifIslemler.Add("+");
                        aktifIslemler.Add("-");
                        aktifIslemler.Add("*");
                        break;
                    case 5:
                    case 6:
                        aktifIslemler.Add("+");
                        aktifIslemler.Add("-");
                        aktifIslemler.Add("*");
                        aktifIslemler.Add("/");
                        break;
                    default:
                        aktifIslemler.Add("+");
                        break;
                }
            }

            // Eğer hiçbir işlem seçilmemişse (Ayarlar'da hepsi kapatılırsa), en azından toplamayı ekle.
            if (aktifIslemler.Count == 0)
            {
                aktifIslemler.Add("+");
            }

            for (int i = 0; i < TOPLAM_SORU_SAYISI; i++) { int sayi1 = 0, sayi2 = 0; string islem = aktifIslemler[rastgele.Next(0, aktifIslemler.Count)]; switch (seviye) { case 1: sayi1 = rastgele.Next(1, 10); sayi2 = rastgele.Next(1, 10); break; case 2: sayi1 = rastgele.Next(10, 50); sayi2 = rastgele.Next(10, 50); break; case 3: sayi1 = rastgele.Next(10, 100); sayi2 = rastgele.Next(10, 100); break; case 4: sayi1 = rastgele.Next(2, 11); sayi2 = rastgele.Next(2, 11); break; case 5: sayi1 = rastgele.Next(10, 51); sayi2 = rastgele.Next(10, 51); break; default: sayi1 = rastgele.Next(10, 101); sayi2 = rastgele.Next(10, 101); break; } tumSorular.Add(new Soru(sayi1, sayi2, islem)); }

            switch (seviye) { case 1: toplamSure = 90; break; case 2: toplamSure = 120; break; case 3: toplamSure = 140; break; case 4: toplamSure = 180; break; case 5: toplamSure = 210; break; default: toplamSure = 240; break; }
            kalanSure = toplamSure; pbZaman.Maximum = toplamSure; pbZaman.Value = kalanSure; timerSeviye.Start();
            SıradakiSoruyuGoster();
        }

        void ArayuzuGuncelle()
        {
            lblSeviye.Text = $"Seviye: {mevcutSeviye}";
            lblSkor.Text = $"Dogru: {dogruSayisi} / Yanlis: {yanlisSayisi}";
            int gecerliSoruIndex = Math.Min(mevcutSoruIndex, TOPLAM_SORU_SAYISI - 1);
            int mevcutBlok = (gecerliSoruIndex / 5) + 1;
            int soruNoInBlok = (gecerliSoruIndex % 5) + 1;
            lblBlok.Text = $"Blok: {mevcutBlok} / 4";
            lblSoruSayac.Text = $"Soru: {soruNoInBlok} / 5";
        }

        void SeviyeyiBitir()
        {
            timerSeviye.Stop();
            seviyePuani += kalanSure;
            toplamOyunPuani += seviyePuani;
            if (dogruSayisi >= 11)
            {
                YildizlariGoster(dogruSayisi);
                if (mevcutSeviye < 6)
                {
                    MessageBox.Show($"Tebrikler, {mevcutSeviye}. seviyeyi geçtin!", "SEVİYE ATLANDI!");
                    mevcutSeviye++;
                    SeviyeyiKaydet(mevcutSeviye);
                    OyunuBaslat(mevcutSeviye);
                }
                else
                {
                    MessageBox.Show($"İNANILMAZ! OYUNU BİTİRDİN!\n\nToplam Puanın: {toplamOyunPuani}", "TEBRİKLER ŞAMPİYON!");
                    YeniSkorEkle(toplamOyunPuani);
                    if (File.Exists(kayitDosyasiAdi)) { File.Delete(kayitDosyasiAdi); }
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show($"Üzgünüm, {mevcutSeviye}. seviyeyi geçemedin. Tekrar denemelisin.", "BAŞARAMADIN!");
                OyunuBaslat(mevcutSeviye);
            }
        }

        void YildizlariSifirla()
        {
            pbYildiz1.Image = Resources.yildiz_bos;
            pbYildiz2.Image = Resources.yildiz_bos;
            pbYildiz3.Image = Resources.yildiz_bos;
        }

        void YildizlariGoster(int dogruSayisi)
        {
            if (dogruSayisi >= 11 && dogruSayisi <= 15) { pbYildiz1.Image = Resources.yildiz_dolu; pbYildiz2.Image = Resources.yildiz_bos; pbYildiz3.Image = Resources.yildiz_bos; }
            else if (dogruSayisi >= 16 && dogruSayisi <= 18) { pbYildiz1.Image = Resources.yildiz_dolu; pbYildiz2.Image = Resources.yildiz_dolu; pbYildiz3.Image = Resources.yildiz_bos; }
            else if (dogruSayisi >= 19) { pbYildiz1.Image = Resources.yildiz_dolu; pbYildiz2.Image = Resources.yildiz_dolu; pbYildiz3.Image = Resources.yildiz_dolu; }
        }

        private void CevabiKontrolEt() { if (!int.TryParse(txtCevap.Text, out int kullaniciCevabi)) { return; } if (kullaniciCevabi == mevcutSoru.DogruCevap) { dogruSayisi++; seviyePuani += 10; } else { yanlisSayisi++; } mevcutSoruIndex++; SıradakiSoruyuGoster(); }
        private void txtCevap_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { CevabiKontrolEt(); e.SuppressKeyPress = true; } }
        private void btnAnaMenu_Click(object sender, EventArgs e) { timerSeviye.Stop(); DialogResult result = MessageBox.Show("Ana menüye dönmek istediğinize emin misiniz?\nMevcut oyun ilerlemeniz iptal edilecek.", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); if (result == DialogResult.Yes) { this.Close(); } else { timerSeviye.Start(); } }
        private void btnAyarlar_Click(object sender, EventArgs e) { timerSeviye.Stop(); AyarlarForm ayarlarEkrani = new AyarlarForm(); ayarlarEkrani.ShowDialog(); timerSeviye.Start(); }
        private void btnPas_Click(object sender, EventArgs e) { if (mevcutSoru.PasGecildiMi) { yanlisSayisi++; } else { mevcutSoru.PasGecildiMi = true; pasGecilenSorular.Add(mevcutSoru); } mevcutSoruIndex++; SıradakiSoruyuGoster(); }
        private void timerSeviye_Tick(object sender, EventArgs e) { kalanSure--; if (kalanSure >= 0) { lblZaman.Text = $"Süre: {kalanSure}"; pbZaman.Value = kalanSure; } if (kalanSure < 0) { timerSeviye.Stop(); CustomMsgBox.Show("Süreniz doldu!\nSeviyeye yeniden başlamalısınız."); OyunuBaslat(mevcutSeviye); } }
        private void btnSkorlar_Click(object sender, EventArgs e) { timerSeviye.Stop(); SkorForm skorEkrani = new SkorForm(); skorEkrani.SkorlariGoster(skorListesi); skorEkrani.ShowDialog(); timerSeviye.Start(); }
        void SıradakiSoruyuGoster() { ArayuzuGuncelle(); if (mevcutSoruIndex >= TOPLAM_SORU_SAYISI && pasGecilenSorular.Count == 0) { SeviyeyiBitir(); return; } if (mevcutSoruIndex >= TOPLAM_SORU_SAYISI) { mevcutSoru = pasGecilenSorular[0]; pasGecilenSorular.RemoveAt(0); } else { mevcutSoru = tumSorular[mevcutSoruIndex]; } lblSoru.Text = mevcutSoru.SoruMetniniGetir(); txtCevap.Clear(); txtCevap.Focus(); }
        void SeviyeyiKaydet(int seviye) { try { File.WriteAllText(kayitDosyasiAdi, seviye.ToString()); } catch { /* ignored */ } }
        void SkorlariYukle() { if (File.Exists(skorDosyaAdi)) { try { string json = File.ReadAllText(skorDosyaAdi); skorListesi = JsonConvert.DeserializeObject<List<SkorEntry>>(json); } catch { skorListesi = new List<SkorEntry>(); } } else { skorListesi = new List<SkorEntry>(); } }
        void SkorlariKaydet() { try { string json = JsonConvert.SerializeObject(skorListesi, Formatting.Indented); File.WriteAllText(skorDosyaAdi, json); } catch { /* ignored */ } }
        void YeniSkorEkle(int yeniPuan) { string oyuncuAdi = Interaction.InputBox("Tebrikler! Skor listesine girdin.\nLütfen adını gir:", "Yeni Yüksek Skor!", "Oyuncu"); if (string.IsNullOrWhiteSpace(oyuncuAdi)) { oyuncuAdi = "İsimsiz Kahraman"; } skorListesi.Add(new SkorEntry { OyuncuAdi = oyuncuAdi, Puan = yeniPuan }); skorListesi = skorListesi.OrderByDescending(s => s.Puan).Take(10).ToList(); SkorlariKaydet(); }
    }
}




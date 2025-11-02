namespace MatematikMacerasi
{
    public class Soru
    {
        public int Sayi1 { get; private set; }
        public int Sayi2 { get; private set; }
        public string IslemTuru { get; private set; }
        public int DogruCevap { get; private set; }
        public bool PasGecildiMi { get; set; }

        public Soru(int sayi1, int sayi2, string islemTuru)
        {
            this.IslemTuru = islemTuru;
            this.PasGecildiMi = false;

            // Dört işlemi de yönetecek bir yapı kuralım
            switch (islemTuru)
            {
                case "+":
                    this.Sayi1 = sayi1;
                    this.Sayi2 = sayi2;
                    this.DogruCevap = sayi1 + sayi2;
                    break;
                case "-":
                    // Çıkarma işleminde sonucun negatif olmasını istemiyoruz (ilkokul seviyesi).
                    // Bu yüzden her zaman büyük sayıdan küçüğü çıkaralım.
                    if (sayi1 > sayi2)
                    {
                        this.Sayi1 = sayi1;
                        this.Sayi2 = sayi2;
                    }
                    else
                    {
                        this.Sayi1 = sayi2;
                        this.Sayi2 = sayi1;
                    }
                    this.DogruCevap = this.Sayi1 - this.Sayi2;
                    break;
                case "*":
                    this.Sayi1 = sayi1;
                    this.Sayi2 = sayi2;
                    this.DogruCevap = sayi1 * sayi2;
                    break;
                case "/":
                    // Bölme işleminde tam bölünebilen sayılar üretmeliyiz.
                    // Önce çarpma yaparak tam bölünebilen bir sayı bulalım.
                    int bolen = sayi2;
                    if (bolen == 0) bolen = 1; // Sıfıra bölme hatasını engelle
                    int bolunen = sayi1 * bolen;

                    this.Sayi1 = bolunen;
                    this.Sayi2 = bolen;
                    this.DogruCevap = this.Sayi1 / this.Sayi2;
                    break;
            }
        }

        public string SoruMetniniGetir()
        {
            return $"{this.Sayi1} {this.IslemTuru} {this.Sayi2} = ?";
        }
    }
}
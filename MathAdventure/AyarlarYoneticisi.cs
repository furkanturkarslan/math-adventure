public static class AyarlarYoneticisi
{
    public static bool ToplamaAktif { get; set; }
    public static bool CikarmaAktif { get; set; }
    public static bool CarpmaAktif { get; set; }
    public static bool BolmeAktif { get; set; }
    public static bool AyarlarUygulandi { get; set; } = false;

    public static void Reset()
    {
        //Bu sadece bir başlangıç değeri, oyun kendisi seviyeye göre belilrleyecek.
        ToplamaAktif = true;
        CikarmaAktif = true;
        CarpmaAktif = true;
        BolmeAktif = true;
        AyarlarUygulandi = false;
    }

    public static void AyarlariKaydet(){
    }

    public static void AyarlariYukle(){
    }
}
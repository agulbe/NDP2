namespace Ders11a
{
    public delegate string? CihazEventHandler();
    public static class Cihaz
    {
        public static CihazEventHandler Faaliyet = new(Ac);

        public static string? Ac()
        {
            Faaliyet = Kapat;
            return "Cihaz açıldı.";
        }

        public static string? Kapat()
        {
            Faaliyet = Ac;
            return "Cihaz kapaıldı.";
        }

        public static string? Kontrol()
        {
            return Faaliyet();
        }
    }
}

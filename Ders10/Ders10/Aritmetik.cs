namespace Ders10
{
    public static class Aritmetik
    {
        public static bool TekMi(int sayi) => sayi % 2 == 1;

        public static double Mutlak(double sayi) => (sayi < 0) ? -sayi : sayi;

        public static int Signum(double sayi)
        {
            return (sayi < 0) ? -1 : (sayi > 0) ? 1 : 0;
        }

        public static bool Asal(int sayi)
        {
            bool asal = true;
            if (sayi <= 0)
                throw new ArgumentException("Lütfen pozitif sayi gönderiniz.");
            if (sayi == 1) return false;

            int karekok = (int)Math.Sqrt(sayi);
            for(int i=2;i<=karekok;i++)
                if (sayi % i == 0)
                    return false;

            return asal;
        }

        public static (int, int) Bol(int bolunen, int bolen)
        {
            return (bolunen / bolen, bolunen % bolen);
        }

        public static void Fulle(out int a)
        {
            a = int.MaxValue;
        }
    }
}

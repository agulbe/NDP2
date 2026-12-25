using System.Net.Mime;

namespace Ders15a
{
    public static class Statistics
    {

        static Statistics()
        {            
        }

        // Ortalama
        public static double AritmetikOrtalama(double[] dizi)
        {
            double toplam=0.0;
            for (int i = 0; i < dizi.Length; i++)
                toplam += dizi[i];
            return toplam / dizi.Length;
        }

        public static double Varyans(double[] dizi)
        {
            double ortalama = AritmetikOrtalama(dizi);
            double toplam = 0.0, fark, kare;
            foreach(double sayi in dizi)
            {
                fark = sayi - ortalama;
                kare = fark * fark;
                toplam += kare;
            }
            return toplam / dizi.Length;
        }

        public static double StandartSapma(double[] dizi)
        {
            return Math.Sqrt(Varyans(dizi));
        }

        public static double Ortanca(double[] dizi)
        {
            double[] kopya = new double[dizi.Length];
            dizi.CopyTo(kopya);
            Array.Sort(kopya);
            double median;
            if (dizi.Length % 2 == 0)
                median = (dizi[dizi.Length / 2] + dizi[dizi.Length / 2 - 1])/2;
            else
                median = dizi[(dizi.Length) / 2];
            return median;
        }

        public static (double Oge, double Tekrar) Mod(double[] dizi)
        {
            double oge = dizi[0], tekrar = 1, mOge = dizi[0], mTekrar=1;
            for(int i=1; i<dizi.Length;i++)
                if (dizi[i] == oge)
                    tekrar++;
                else
                {
                    if(tekrar > mTekrar)
                    {
                        mOge = oge;
                        mTekrar= tekrar;
                    }
                    oge = dizi[i];
                    tekrar = 1;
                }
            return (mOge, mTekrar);
        }
    }
}

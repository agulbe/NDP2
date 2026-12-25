namespace Ders19b
{
    public enum Isaret { Pozitif, Negatif}
    public class RasyonelSayi
    {
        protected ulong pay;
        protected ulong payda;
        protected sbyte isaret;

        public RasyonelSayi(Isaret isaret, ulong pay, ulong payda)
        {
            this.isaret = (sbyte)(isaret==Isaret.Negatif? -1 : 1);
            this.pay = pay;
            this.payda = payda;
        }

        public RasyonelSayi(double sayi)
        {
            isaret = (sbyte)(sayi < 0 ? -1 : 1);
            sayi *= isaret;
            // pay = sayi;
            payda = 1;
            while(sayi % 1 != 0)
            {
                sayi *= 10;
                payda *= 10;
            }
            pay = (ulong)sayi;

            ulong ebob = Ebob(pay, payda);
            pay /= ebob;
            payda /= ebob;
        }

        public RasyonelSayi Topla(RasyonelSayi sayi)
        {
            decimal yeniPay = (this.isaret * (decimal)this.pay * sayi.payda + sayi.isaret * (decimal)sayi.pay * this.payda);
            sbyte yeniIsaret = (sbyte)(yeniPay < 0 ? -1 : 1);
            decimal yeniPayda = ((decimal)this.payda * sayi.payda);
            yeniPay *= yeniIsaret;
            decimal ebob = Ebob((ulong)yeniPay, (ulong)yeniPayda);
            yeniPay /= ebob;
            yeniPayda /= ebob;
            Isaret yi = yeniIsaret == -1 ? Isaret.Negatif : Isaret.Pozitif;
            return new RasyonelSayi(yi, (ulong)yeniPay, (ulong)yeniPayda);
        }

        private ulong Ebob(ulong m, ulong n)
        {
            if (n == 0) return m;
            return Ebob(n, m % n);
        }

        public override string ToString()
        {
            return (isaret < 0 ? "-" : "") + pay + "/" + payda;
        }

    }
}

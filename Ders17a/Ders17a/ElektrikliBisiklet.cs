namespace Ders17a
{
    internal sealed class ElektrikliBisiklet : Bisiklet
    {

        public int Kapasite { get; set; }

        public int AzamiHiz { get; set; }

        public ElektrikliBisiklet( int hiz, int vts, int tkr=2)
        {
            TekerSayisi = tkr;
            this.hiz = hiz;
            Vites = vts;
        }

        public new void Hizlan(int h)
        {
            hiz += h;
            if (hiz > AzamiHiz)
                hiz = AzamiHiz;
        }

    }
}

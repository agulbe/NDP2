namespace Araclar
{
    public enum VitesTuru {  Manuel, YariOtomatik, TamOtomatik }

    public class Araba
    {
        public int ModelYili { get; set; }
        internal string? Marka { get; set; }
        internal protected string? Renk { get; set; }
        private protected decimal Fiyat;
        protected bool FullPaket { get; set; }
        protected VitesTuru Vites { get; set; }
        private double SilindirHacmi { get; set; }
        public Araba(string? marka, int modelYili)
        {
            Marka = marka;
            ModelYili = modelYili;
        }

        public override string ToString()
        {
            return Marka + " ("+ModelYili+")";
        }
    }
}

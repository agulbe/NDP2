// Farklı projede Türemiş sınıf

using Araclar;

namespace Siniflar
{
    public class Kamyon : Araba
    {
        public double KasaHacmi { get; set; }

        public Kamyon(string? marka, int modelYili): base(marka, modelYili) 
        {            
        }

        private void Deneme()
        {
            Araba araba = new("Fiat", 2020);


            ModelYili = 2026;
            Renk = "Purple";
            FullPaket = true;
            Vites = VitesTuru.TamOtomatik;
            
        }
    }
}

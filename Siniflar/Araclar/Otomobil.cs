// Aynı projede Türeyen sınıf
namespace Araclar
{
    public class Otomobil : Araba
    {
        public Araba arabam;


        public Otomobil(string? marka, int modelYili): base(marka, modelYili) 
        {
        }

        public void Deneme()
        {
            arabam = new("BMW", 2026);

            Marka = "Mercedes Benz";
            ModelYili = 2025;
            Renk = "Yeşil";
            Fiyat = 1_750_000;
            FullPaket = true;
            Vites = VitesTuru.Manuel;

        }
    }
}

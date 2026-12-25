namespace Ders12a
{
    public class Urun
    {
        public delegate bool UrunEventHandler(object? sender, UrunEventArgs e);  // Temsilci tanımlama
        public event UrunEventHandler StokAzaldi; // Olay tanımlama

        private static int kod = 0;
        public int Id { get; private set; }

        public string? Ad { get; set; }

        public int KritikStokSeviyesi { get; set; }

        private int stokMiktari;

        public int StokMiktari
        {
            get { return stokMiktari; }
            set 
            {
                if (value < KritikStokSeviyesi && StokAzaldi != null) // 
                {
                    UrunEventArgs args = new()
                    {
                        OncekiMiktar = stokMiktari,
                        IstenenMiktar = value,
                        SiparisMiktari = KritikStokSeviyesi - value
                    };
                    stokMiktari = value;
                    bool v = StokAzaldi(this, args); // Olay tetikleme ve olay metodunu çalıştırma                    
                }
                else
                    stokMiktari = value;
            }
        }

        public decimal BirimFiyat { get; set; }

        public Urun(string? ad, decimal fiyat, int stok, int kritik)
        {
            Id = ++kod;
            Ad = ad;
            BirimFiyat = fiyat;
            StokMiktari = stok;
            KritikStokSeviyesi = kritik;
        }

        public override string ToString()
        {
            return Ad + " ("+StokMiktari+")";
        }
    }
}

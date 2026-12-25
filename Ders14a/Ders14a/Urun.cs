namespace Ders14a
{
    public class Urun
    {
        public delegate void UrunEventHandler(object? sender, YeniUrunEventArgs e);
        public event UrunEventHandler? YeniUrunEklendi;

        public string? Ad { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal StokMiktari { get; set; }

        public Urun(string? ad, decimal fiyat, decimal miktar /*, UrunEventHandler handler=null */)
        {
            Ad = ad;
            BirimFiyat = fiyat;
            StokMiktari = miktar;
            //YeniUrunEklendi += handler;
            //if (YeniUrunEklendi != null)
            //    YeniUrunEklendi(this, new YeniUrunEventArgs(fiyat * miktar));
        }
    }
}

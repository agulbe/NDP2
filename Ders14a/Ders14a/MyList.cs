

namespace Ders14a
{
    internal class MyList<T> : List<T>
    {
        // delege
        public delegate void UrunEventHandler(object? sender, YeniUrunEventArgs e);

        // olay
        public event UrunEventHandler? YeniUrunEklendi;
        public new void Add(T oge)
        {
            base.Add(oge);
            Urun urun = oge as Urun;
            if (YeniUrunEklendi!=null)
                YeniUrunEklendi(oge, new YeniUrunEventArgs(urun.BirimFiyat * urun.StokMiktari));
        }

    }
}

namespace Ders14a
{
    public class YeniUrunEventArgs : EventArgs
    {
        public decimal StokDegeri { get; set; }

        public YeniUrunEventArgs(decimal deger)
        {
            StokDegeri = deger; 
        }
    }
}

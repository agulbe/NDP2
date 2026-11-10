namespace Ders09
{
    internal class Ogrenci
    {
        public long Numara { get; set; }
        public string? Ad { get; set; }
        public string? Birim { get; set; }
        public string? Bolum { get; set; }
        public double Gano { get; set; }

        public override string ToString()
        {
            return Ad+" ("+Numara+")";
        }
    }
}

namespace Ders17a
{
    public class Bisiklet : Arac
    {
        public int Vites { get; set; }
        public Bisiklet()
        {
            TekerSayisi = 2;
            Vites = 1;
            hiz = 0;
        }

        public new void Hizlan(int h)
        {
            hiz = h;
        }
    }
}

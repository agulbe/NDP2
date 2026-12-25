namespace Ders17a
{
    public class Arac
    {
        public int TekerSayisi { get; set; }
        protected int hiz { get; set; }
        public void Hizlan(int h)
        {
            hiz += h;
        }
    }
}

namespace Ders18b
{
    public class Baba : Dede
    {
        public Baba(string? araba="BMW")
        {
            Araba = araba;
        }

        public void Bilgi()
        {
            Console.WriteLine(Araba);
            Console.WriteLine(Ev);
        }
    }
}

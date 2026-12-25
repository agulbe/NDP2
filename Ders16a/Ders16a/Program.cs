namespace Ders16a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Varlik varlik = new();
            varlik.Dog();

            //Hayalet hayalet = new();
            //Hayalet.Dog();

            Casper casper = new();
            casper.Dog();
            casper.Korkut();
            casper.SakaYap();
        }
    }
}

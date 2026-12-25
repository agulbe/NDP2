namespace Ders19b
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Abstraction
            // Encapsulation

            RasyonelSayi sayi = new(5.718);
            Console.WriteLine( sayi);

            RasyonelSayi toplam = sayi.Topla(new(Isaret.Negatif, 59, 500));
            Console.WriteLine(toplam);
        }
    }
}

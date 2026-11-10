namespace Ders10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("11 sayısı Tek mi? " + Aritmetik.TekMi(11));
            Console.WriteLine("11 sayısının mutlak değeri " + Aritmetik.Mutlak(11));
            Console.WriteLine("11 sayısı asal mı? " + Aritmetik.Asal(11));
            int x;
            Aritmetik.Fulle(out x);
            Console.WriteLine(x);
        }
    }
}

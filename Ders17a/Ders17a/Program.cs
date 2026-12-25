namespace Ders17a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String mesaj = "Merhaba.";
            StreamReader dosya = new StreamReader(@"C:\Users\lenovo\source\repos\YazılımMimarileriEkip2025.txt");
            Console.WriteLine(mesaj);
            Console.Write("Elektrikli bisikletin tekerlek sayısı:  ");
            int teker = int.Parse(Console.ReadLine()!);
            ElektrikliBisiklet ebis = new(0, 1, teker);

            string? ad = "Aziz";
            string? soyad = "MAYYUF";

            var Ogrenci = new { Ad = ad, Soyad=soyad, Bisiklet = new ElektrikliBisiklet(1,0) };
            ad = "Muhammed";
            Console.WriteLine($"{Ogrenci.Ad} {Ogrenci.Soyad}");

            

        }
    }
}

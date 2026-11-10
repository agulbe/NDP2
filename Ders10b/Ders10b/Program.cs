using System.Security.Cryptography.X509Certificates;

namespace Ders10b
{
    internal class Program
    {
        public delegate void IslemEventHandler(double x, double y);

        private static void Topla(double x, double y)
        {
            Console.WriteLine(x+y);
        }
        private static void Carp(double x, double y)
        {  Console.WriteLine(x*y); }
        private static void Cikar(double x, double y){ Console.WriteLine(x-y); }
        private static void Bol(double x, double y) {  Console.WriteLine(x/y); }
        private static void Yuzde(double x, double y){ Console.WriteLine(x*y/100); }
        private static void Mutlak(double x) {  Console.WriteLine(x<0?-x:x); }
        static void Main(string[] args)
        {
            IslemEventHandler islem = new(Topla);

            islem += Carp;
            Console.WriteLine("-----");
            islem(15, 20);

            islem -= Topla;

            islem += Cikar;
            Console.WriteLine("------");
            islem(15, 20);


            islem += Bol;
            Console.WriteLine("------");
            islem(15, 20);

            islem -= Cikar;
            islem -= Bol;
            islem += Yuzde;

            Console.WriteLine("-------");
            islem(15, 20);

            // islem += Mutlak;
        }
    }
}

// Farklı projede Farklı sınıf
using Araclar;

namespace Siniflar
{
    internal class Program
    {

        static private int a;

        static void Main(string[] args)
        {
            Araba araba = new("Ford", 2027);
            araba.ModelYili = 2026;   
            a = araba.ModelYili;
        }
    }
}

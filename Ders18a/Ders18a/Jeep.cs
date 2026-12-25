using System.Drawing;

namespace Ders18a
{
    internal class Jeep : Araba
    {
        public Jeep(string? mrk, int mdl):base(mrk, mdl, Color.Red)
        {
            Console.WriteLine("Jeep oluştu.");
        }
    }
}

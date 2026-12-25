using System.Drawing;

namespace Ders18a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Araba araba = new("TOGG", 2025);

            //araba.BilgiVer();
            //araba.ModelYukselt();
            //araba.BilgiVer();

            //Araba yeniAraba = new("Fiat", 2010, Color.Gray);

            Jeep jeep = new("Chevy", 2023);
            jeep.Renk = Color.Navy;
        }
    }
}

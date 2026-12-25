using System;
using System.Collections.Generic;
using System.Text;

namespace Ders16a
{
    public class Casper : Hayalet // Temel sınıf: Hayalet, Türemiş sınıf: Casper
    {
        public override void DuvardanGec()
        {
            //
        }

        public new void Korkut()
        {
            Console.WriteLine("Boo!");
        }

        public override void ZiyaretEt()
        {
            Console.WriteLine("Merhaba, ben geldim.");
        }

        //public override void SakaYap()
        //{
        //    Console.WriteLine("Ben de şaka yapabilirim");
        //}
 
    }
}

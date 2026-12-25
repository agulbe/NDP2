using System.Net.Http.Headers;

namespace Ders16a
{
    public abstract class Hayalet : Varlik // Temel sınıf: Varlik,  Türeyen sınıf: Hayalet
    {
        public void Korkut()
        {
            Console.WriteLine("Bö!");
        }

        public abstract void  DuvardanGec();

        public abstract void ZiyaretEt();
        //{
        //    Console.WriteLine("Gece ziyaretine geldim.");
        //}

        public virtual void SakaYap()
        {
            Console.WriteLine("Şaka yapıyorum.");
        }
    }
}

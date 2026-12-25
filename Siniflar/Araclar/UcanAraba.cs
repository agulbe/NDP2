namespace Araclar
{
    public class UcanAraba: Araba, IFlyable, IComparable //, Kus
    {

        public UcanAraba(string? m, int y): base(m,y)
        {            
        }

        public int CompareTo(object? obj)
        {
            if (obj is Araba araba) return araba.ModelYili - ModelYili;
            else return -1;
        }

        public void Fly()
        {
            Console.WriteLine("Uçuyorum.");
        }
    }
}

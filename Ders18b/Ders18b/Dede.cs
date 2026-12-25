using System.Runtime.Serialization;

namespace Ders18b
{
    public class Dede : IArabasiOlabilir, IEviOlabilir, IComparable, IDisposable, ISerializable
    {
        private string? araba;
        public string? Araba { get => araba; set => araba=value; }

        private string? ev;
        public string? Ev { get => ev; set => ev=value; }

        public void Bilgi()
        {
            Console.WriteLine(Araba);
            Console.WriteLine(Ev);
        }

        public int CompareTo(object? obj)
        {
            Dede nesne = obj as Dede;
            return this.Araba.CompareTo(nesne.Araba);
        }

        public void Dispose()
        {
            araba = null;
            ev = null;
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            throw new Exception("Henüz kodlanmadım.");
        }

        public decimal KrediCek(decimal talep)
        {
            return talep * 0.8m;
        }
    }
}

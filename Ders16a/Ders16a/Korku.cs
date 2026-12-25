namespace Ders16a
{
    public class Korku
    {
        public virtual string? KorkuAdi { get; set; }
        public virtual void Olus()
        {
            Console.WriteLine("Merhaba, ben senin yeni korkun.");
        }

        public virtual void Kaybol()
        {
            Console.WriteLine("Hoşçakal! Beni yendin.");
        }
    }
}

namespace Ders18a
{
    public class Arac // (string? marka)
    {
        string? marka;
        public Arac()
        {
            Console.WriteLine("    Araç oluştu.");
        }
        public void  BilgiVer()
        {
            Console.WriteLine($"Aracımızın markası {marka}");
        }
    }
}

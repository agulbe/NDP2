namespace Ders15a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Globals.ProgramBaslangicZamani.ToString());
            Console.WriteLine(DateTime.Now.ToString("hh:mm:s::FFF"));
            double[] dizi = [1, 3, 3, 3,3,3,3, 1.5, 6, 6, 6, 6, 7.8, 9,9,9,9,9, 12];
            // 1  1.5  3  6  7.8  9  12
            (double Mod, double Tekrar) = Statistics.Mod(dizi);
            Console.WriteLine($"{Mod} sayısı {Tekrar} kez tekrar etmiştir.");

            Console.WriteLine("Sistem dili: " + Globals.SistemDili);
            Console.WriteLine(Globals.ProgramBaslangicZamani.ToString("hh:mm:s::FFF"));
            // Statistics istatistik = new();
            // Math
            // Console
            // File
            // Convert
            // Path


        }
    }
}

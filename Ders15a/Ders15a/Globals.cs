namespace Ders15a
{
    public static class Globals
    {
        public const double Pi = 3.1415927;
        public const double e = 2.718;
        public static string? SistemDili = "Türkçe";
        public static string? AltyaziDili;
        public static readonly DateTime ProgramBaslangicZamani;
        private static int seed; 
        static Globals()
        {
            ProgramBaslangicZamani = DateTime.Now;
            AltyaziDili = "English";
            //Console.Write("Seed: ");
            //seed = int.Parse(Console.ReadLine()??"42");
        }

    }
}

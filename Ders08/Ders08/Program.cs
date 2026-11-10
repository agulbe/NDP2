namespace Ders08
{
    internal class Program
    {
        static void DisplaySet(HashSet<string> set)
        {
            Console.Write("   { ");
            foreach (string i in set)
            {
                Console.Write(" {0} ", i);
            }
            Console.WriteLine(" }");
        }
        static void Main(string[] args)
        {
            // HashSet
            HashSet<string> kume = new() {"Ali","Berk","Can","Cem" };

            kume.Add("Hibeh");
            kume.Add("Mehmet");
            kume.Add("Umut");
            kume.Add("Muhammed");
            kume.Add("Mehmet");


            /*
            int i = 0;
            foreach(string s in kume)
                Console.WriteLine(++i+": "+s);

            List<string> list = new List<string>() { "Ali", "Berk", "Can", "Cem" };
            list.Add("Hibeh");
            list.Add("Mehmet");
            list.Add("Umut");
            list.Add("Muhammed");
            list.Add("Mehmet");

            i = 0;
            foreach(string s in list)
                Console.WriteLine(++i + ": " + s);

            Queue<string> q = new Queue<string>();
            q.Enqueue("Ali");
            q.Enqueue("Berk");
            q.Enqueue("Can");
            q.Enqueue("Cem");
            q.Enqueue("Hibeh");
            q.Enqueue("Mehmet");
            q.Enqueue("Umut");
            q.Enqueue("Muhammed");
            q.Enqueue("Mehmet");
            i = 0;
            foreach (string s in q)
                Console.WriteLine(++i + ": " + s);
            */


            // Diziden kümeye
            string?[] kankalar = ["Kaan","Cem","Ali","Murat","Mete","İhsan","Okan"];
            HashSet<string> dostlar = new(kankalar);

            // Kümeden diziye
            string?[] arkadaslar = kume.ToArray();

            // Çakışma / Örtüşme
            bool ortusme = kume.Overlaps(dostlar);
            if(ortusme)
                Console.WriteLine("Örtüşme var.");
            else
                Console.WriteLine("Hepsi yeni arkadaşlar.");

            Console.WriteLine("--- İlk küme ---");
            DisplaySet(kume);
            Console.WriteLine("--- İkinci küme ---");
            DisplaySet(dostlar);

            HashSet<string> kankiler = new(kume);
            kume.SymmetricExceptWith(dostlar); //  A\B U B\A
            Console.WriteLine("---SymmetricExceptWith sonrasında---");
            DisplaySet(kume);

            kume = new(kankiler);
            // Eleman silme
            dostlar.Remove("İhsan");
            Console.WriteLine("--- İhsan'ı sildik ---");
            DisplaySet(dostlar);

            //dostlar.Clear();
            //Console.WriteLine("--- Clear'dan sonra ---");
            //foreach (string oge in dostlar)
            //    Console.WriteLine(oge);

            // Birleşme
            
            kume.UnionWith(dostlar);
            Console.WriteLine("--- Birleşmeden sonra ---");
            DisplaySet(kume);

            kume = new(kankiler);
            // Kesişme
            kume.IntersectWith(dostlar);
            Console.WriteLine("--- Kesişmeden sonra ---");
            DisplaySet(kume);

            kume = new(kankiler);
            // Fark
            kume.ExceptWith(dostlar);
            Console.WriteLine("--- Farktan sonra ---");
            DisplaySet(kume);                       
        }
    }
}

namespace Ders07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // List: Generic
            List<string> liste = new() {"Ahmet","Burcu","Cem","Deniz" };

            // Eleman sayısı
            Console.WriteLine($"Listede {liste.Count} eleman var.");

            // Eleman ekleme
            // Add(<öge>)
            liste.Add("Eda");
            liste.Add("Faik");

            // Insert
            // Insert(<index>, <öge>)
            liste.Insert(2, "Can");
            liste.Insert(6, "Ela");

            // AddRange(<liste>)
            List<string> karaListe = new() { "Ayşe", "Berk", "Cenk", "Osman" };
            liste.AddRange(karaListe);

            // InsertRange(<index>, <liste>)
            List<string> kankalar = new() { "Musa", "Fatma", "Ali" };
            liste.InsertRange(0, kankalar);


            // Eleman bulma
            // Contains(<oge>) => bool: true öge var, false öge yok
            // IndexOf(<oge>) => int: -1 öge yok, [0, Count) ogenin indisi
            string aranan = "Ali";
            liste[2] = "Alican";
            if(liste.Contains(aranan))
                Console.WriteLine("{0} listede {1}. sırada yer alıyor.",
                        aranan, liste.IndexOf(aranan) + 1);
            else
                Console.WriteLine(aranan+" listede yok!");

            // Öğe silme
            // Remove(<oge>)
            string silinecek = "Osman";
            if (liste.Contains(silinecek))
                liste.Remove(silinecek);
            else
                Console.WriteLine(silinecek+" listede bulunamadı.");

            // RemoveAt(<index>)
            string yokEdilecek = "Berk";
            int indis = liste.IndexOf(yokEdilecek);
            if (indis >= 0)
                liste.RemoveAt(indis);

            liste.Reverse();

            Console.WriteLine("--- foreach ile");
            foreach(string oge in liste)
                Console.WriteLine(oge);
            Console.WriteLine("\n--- for ile");
            for(int i=liste.Count-1; i>=0;i--)
                Console.WriteLine(liste[i]);

            // Listeyi diziye kopyalama
            string[] listem = new string[liste.Count];
            liste.CopyTo(listem, 0);

            liste.Clear();

            //Diziden liste oluşturma
            string?[] isimler = ["Ata", "Ece", "Nil", "Naz", "Efe", "Nur", "Ege", "Gül"];
            List<string?> Adlar = new( isimler);

            Console.WriteLine("Listede artık {0} öge var.", liste.Count);

            foreach(string? ad in Adlar)
                Console.WriteLine("Arkadaşım "+ad);

            // Lambda ForEach
            Adlar.ForEach(ad => Console.WriteLine("Arkadaşım " + ad));

            // Bütün öğeler kurala uyuyor mu?
            if (Adlar.TrueForAll(ad => ad.Length == 3))
            {
                Console.WriteLine("Bütün adlar 3 harflidir.");
            }

            // Sıralama
            // Sort
            Adlar.Sort();

            // Listeyi bitleştirme
            string arkadaslarim = string.Join(", ", Adlar);
            Console.WriteLine(arkadaslarim);

            var dostlar = Adlar.GetRange(2, 3);
            foreach(string? ad in dostlar)
                Console.WriteLine("Dostum "+ad);

            Console.WriteLine("Sonda {0} var.", dostlar[^1]);
            Console.WriteLine("Sondan bir önce {0} var.", dostlar[^2]);

            // Kapasite
            Console.WriteLine("Dostların kapasitesi: "+dostlar.Capacity);

            List<int> asallar = new(120);
            Console.WriteLine("Asalların kapasitesi: "+ asallar.Capacity);
        }
    }
}

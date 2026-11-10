using System.Collections;

namespace Ders05
{

    class A { }
    internal class Program
    {
        static void Main(string[] args)
        {
            // HashTable
            // 
            //ArrayList liste = new() { "A", "Çetin", 3.14, 250000 };
            //foreach(var oge in liste)
            //    Console.WriteLine(oge);

            Hashtable tablo = new() { { 1, "Bir" }, { 3.14, "Pi" }, { '!', "Ünlem" }, { "Pi", 3.1415927 } };

            // Öğe ekleme
            // Add(<anahtar>, <değer>)
            tablo.Add(true, "Bugün hava güneşli.");

            // Ekle/güncelle
            // <tablo>[<anahtar>] = <değer>;
            tablo[127] = "byte üst sınırı";
            tablo[127] = "2^8 - 1";

            if (tablo.ContainsKey("Pi"))
                Console.WriteLine($"Pi anahtarının değeri {tablo["Pi"]}");
            else
                Console.WriteLine("Pi anahtarı bulunamadı.");

            if (tablo.ContainsValue(1))
                Console.WriteLine(" Var");
            else
                Console.WriteLine(" Yok");

            foreach (var anahtar in tablo.Keys)
                Console.WriteLine(anahtar);

            foreach (var deger in tablo.Values)
                Console.WriteLine(deger);

            Console.WriteLine(tablo[2]);

            // Silme
            // Remove(<anahtar>)
            tablo.Remove(1); // 1: Anahtar
            foreach (DictionaryEntry cift in tablo)
                Console.WriteLine($" Anahtar: {cift.Key}\tDeğer: {cift.Value}");

            // Öğe sayısı
            // Count
            Console.WriteLine(" Clear'dan önce Tablodaki öğe sayısı: " + tablo.Count);

            // Temizleme
            // Clear()
            tablo.Clear();
            Console.WriteLine(" Clear'dan sonra Tablodaki öğe sayısı: " + tablo.Count);


            // Dictionary
            Dictionary<int, string> sozluk = new() { { 1, "Bir" }, { 2, "Ki" }, { 3, "Üç" } };
            // Öğe ekleme
            // Add(<anahtar>,<değer>)
            sozluk.Add(4, "Dört");
            sozluk[5] = "Beş";

            // Güncelleme
            sozluk[2] = "İki";

            if(sozluk.ContainsKey(2))
                Console.WriteLine(sozluk[2]);

            if(sozluk.ContainsValue("Üç"))
                Console.WriteLine("VAR");

            if (sozluk.ContainsKey(5))
                sozluk.Remove(5);

            foreach(int i in sozluk.Keys)
                Console.WriteLine(i);

            foreach(string s in sozluk.Values)
                Console.WriteLine(s);

            foreach(KeyValuePair<int,string> cift in sozluk)
                Console.WriteLine(cift.Key.ToString()+" : "+cift.Value);

            Console.WriteLine("Clear'dan önce öğe sayısı: "+sozluk.Count);
            sozluk.Clear();
            Console.WriteLine("Clear'dan sonra öğe sayısı: " + sozluk.Count);

        }
    }
}

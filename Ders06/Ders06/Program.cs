using System.Collections;

namespace Ders06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sıralı Liste
            // Non-generic
            SortedList siraliListe = new() { 
                {2301060004L,"Hikmet Uğurlu"},
                {2301060010L,"Abdulsamet Dölcek"},
                {2301060012L,"Aleyna Akduman"} 
            };

            // Öğe ekleme
            // Add(<anahtar>, <değer>)
            siraliListe.Add(2301060013L, "Yazılım Mühendisliği");
            siraliListe[2301050027L] = 3.14;
            siraliListe[2303004025L] = "Pi sayısı";
            siraliListe[2301060035L] = "Hilal Yiğit";
            siraliListe[2101050033L] = "Yazen Elahmed";

            object? deger = (siraliListe.ContainsKey(2301050027L)) ? siraliListe[2301050027L] : null;
            Console.WriteLine($" 230105027 değeri = {deger}");

            int indis = siraliListe.IndexOfKey(2301060004L);
            Console.WriteLine($"2301060004L kaçıncı sırada: {indis}");

            indis = siraliListe.IndexOfValue(3.14);
            Console.WriteLine($"3.14 sayısı kaçıncı sırada? {indis}");

            siraliListe[2301050027L] = "Lütfü";

            siraliListe.Remove(2301060013L);

            Console.WriteLine($"Listede {siraliListe.Count} öğe var.");

            foreach( DictionaryEntry oge in siraliListe )
                Console.WriteLine($"  {oge.Key} => {oge.Value}");

            siraliListe.Clear();

            // Generic
            SortedList<string, double> ganolar = new() {
                {"Abdülsamet", 3.95},
                {"Eyüp", 2.92},
                {"Şeyhmus", 2.15} 
            };

            ganolar["Yahya"] = 2;
            ganolar["Ahmet"] = 1.92D;

            foreach( KeyValuePair<string, double> oge in ganolar )
                Console.WriteLine(oge.Key+" => "+oge.Value);
        }
    }
}

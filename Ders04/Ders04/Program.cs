using System.Collections;
namespace Ders04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Yığın: Stack
            // First-In-Last-Out

            Stack yigin = new(); // Non-generic
            Stack<string> kelimeler = new();



            // Yığına öğe ekleme
            // Push(<öğe>)

            yigin.Push("Ahmet");
            yigin.Push(255);
            yigin.Push(3.14);
            yigin.Push(true);
            yigin.Push('Z');

            kelimeler.Push("Ne");
            kelimeler.Push("Mutlu");
            kelimeler.Push("Türküm");
            kelimeler.Push("Diyene");

            Console.WriteLine("-----------------------");
            foreach (object? x in yigin)
                Console.WriteLine(x);

            Console.WriteLine("----------------------");
            foreach(string? kelime in kelimeler)
                Console.WriteLine(kelime);
            Console.WriteLine("-------------------------");

            // Sıradaki öğe
            // Peek()

            Console.WriteLine("Sıradaki öğe: "+yigin.Peek());

            // Yığındaki öğe sayısı
            // Count

            Console.WriteLine($"Yığında {yigin.Count} öğe var.");

            // Yığındaki sıradaki öğeye işlem yapıp yığından çıkarmak
            // Pop() --> Sıradaki öğe

            Console.WriteLine($"Şu an '{yigin.Pop()}' öğesine hizmet veriliyor. Yığında artık {yigin.Count} öğe kaldı.");

            object?[] dizi = yigin.ToArray();
            for(int i = 0; i < dizi.Length; i++ )
                Console.WriteLine(dizi[i]);

            yigin = null; // yigin.Clear();  <
        }
    }
}

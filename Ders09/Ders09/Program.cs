
namespace Ders09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList<Ogrenci> liste = new();

            liste.AddFirst(new Ogrenci()
            {
                Numara = 2301060004,
                Ad = "Hikmet UĞURLU",
                Birim = "Mühendislik Fakültesi",
                Bolum = "Yazılım Mühendisliği",
                Gano = 3.14
            });

            liste.AddLast(new Ogrenci()
            {
                Numara = 2301060007,
                Ad = "Yahya Arda SANDIKÇI",
                Birim = "Mühendislik Fakültesi",
                Bolum = "Yazılım Mühendisliği",
                Gano = 3.25
            });

            liste.AddLast(new Ogrenci()
            {
                Numara = 2301060010,
                Ad = "Abdulsamet DÖLCEK",
                Birim = "Mühendislik Fakültesi",
                Bolum = "Yazılım Mühendisliği",
                Gano = 2.82
            });

            Ogrenci yunus = new()
            {
                Numara = 2301060013,
                Ad = "Yunus Emre TURAN",
                Birim = "Mühendislik Fakültesi",
                Bolum = "Yazılım Mühendisliği",
                Gano = 3.65
            };

            liste.AddLast(yunus);

            Ogrenci aleyna = new()
            {
                Numara = 2301060012,
                Ad = "Aleyna AKDUMAN",
                Birim = "Mühendislik Fakültesi",
                Bolum = "Yazılım Mühendisliği",
                Gano = 2.81
            };

            LinkedListNode<Ogrenci> yunusunAdresi = liste.Find(yunus);

            liste.AddBefore(liste.Find(yunus), aleyna);
            liste.AddBefore(liste.Find(yunus), aleyna);
            liste.AddBefore(liste.Find(yunus), aleyna);

            LinkedListNode<Ogrenci> aleyna1Adres = liste.Find(aleyna);
            LinkedListNode<Ogrenci> aleyna3Adres = liste.FindLast(aleyna);

            foreach (Ogrenci node in liste)
                Console.WriteLine(node.ToString());

            Ogrenci[] ogrenciler = [aleyna, yunus];
            LinkedList<Ogrenci> ogrenciListesi = new(ogrenciler);

            Console.WriteLine("Listede {0} öğrenci var.", liste.Count);
            Console.WriteLine("İlk öğrenci " + liste.First());
            Console.WriteLine("Son öğrenci " + liste.Last());


            Console.WriteLine(" > --- Remove(Aleyna3Adres)");
            liste.Remove(aleyna3Adres);
            foreach (Ogrenci node in liste)
                Console.WriteLine(node.ToString());
            Console.WriteLine(" > --- Remove(Aleyna)");
            liste.Remove(aleyna);
            foreach (Ogrenci node in liste)
                Console.WriteLine(node.ToString());

            //Console.WriteLine(" > --- RemoveFirst()");
            //liste.RemoveFirst();
            //foreach (Ogrenci node in liste)
            //    Console.WriteLine(node.ToString());

            //Console.WriteLine(" > --- RemovLast()");
            //liste.RemoveLast();
            //foreach (Ogrenci node in liste)
            //    Console.WriteLine(node.ToString());


            //Console.WriteLine(" > --- Clear()");
            //liste.Clear();
            //Console.WriteLine("Listede {0} öğrenci var.", liste.Count);

            if(liste.Contains(aleyna))
            {
                LinkedListNode<Ogrenci> listedekiAleynaAdres = liste.Find(aleyna);
                Console.WriteLine("Aleyna'nın Ganosu: "+listedekiAleynaAdres.Value.Gano);
            }
            else
                Console.WriteLine("Aleyna listede yok.");

            aleyna1Adres = liste.Find(aleyna);
            var aleynadanSonraki = aleyna1Adres.Next;
            Console.WriteLine("Aleyna'dan sonraki öğrenci :"+aleynadanSonraki.Value);

            var aleynadanOnceki = aleyna1Adres.Previous;
            Console.WriteLine("Aleyna'dan önceki öğrenci: "+aleynadanOnceki.Value);

        }
    }
}

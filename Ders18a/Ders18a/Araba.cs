using System.Drawing;

namespace Ders18a
{

    // Primary constructor
    // Birincil / öncül kurucu
    public class Araba(string? marka, int model): Arac //(marka ?? null)
    {
        // alan: 
        // ?

        //string? marka { get; } 
        //int model { get;  }

        //public string? Marka { get => marka; set => marka = value;  }
        //public int Model { 
        //    get 
        //    {
        //        return model; 
        //    } 
        //    set
        //    {
        //        model = value;
        //    }
        //}
        public Color Renk { get; set; }

        //public Araba()
        //{
        //    Renk = Color.Red;
        //}
        public Araba(string? mrk, int mdl, Color renk) : this(mrk, mdl)
        {
            Renk = renk;
            Console.WriteLine("  Araba oluştu.");
        }
        public void ModelYukselt(int n=1)
        {
            model += n;
        }

        public new void BilgiVer()
        {
            Console.WriteLine($"Arabamız {model} model bir {marka}.");
        }
    }
}

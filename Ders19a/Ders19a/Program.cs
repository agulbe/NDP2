namespace Ders19a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hayvan haycan  = new();
            haycan.SesCikar();

            Kedi kedi = new();
            kedi.SesCikar();

            Kopek kopek = new();
            kopek.SesCikar();

            haycan = kedi;
            haycan.SesCikar();
            // haycan.Siftin();

            haycan = kopek;
            haycan.SesCikar();
            //haycan.Yuz();

            // kedi = haycan;
            // kopek = haycan;

            // Tekir tekir = new Kedi();
            Kedi tekir = new Tekir();
            tekir.SesCikar();
            tekir.Siftin();
            // tekir.Oyna();

            Tekir Luci = new();
            Luci.SesCikar();
            Luci.Siftin();
            Luci.Oyna();

            haycan = tekir;
            haycan.SesCikar();
            // haycan.Siftin();
            // haycan.Oyna();


            object nesne = kedi;
            // nesne.SesCikar();
            nesne = kopek;
            nesne = haycan;
            nesne = tekir;
            nesne = Luci;
            ///////////////////////////////////
            ///
            Hayvan hayvan = new();
            Kedi minnos = (Kedi)hayvan;
            minnos.SesCikar();
        }
    }
}

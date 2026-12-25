namespace Ders12a
{
    public partial class Form1 : Form
    {
        List<Urun> liste;
        int Selected;
        public Form1()
        {
            InitializeComponent();

            Urunler();
        }

        // Olay metodu
        private bool UrunStoguAzaldi(object? sender, UrunEventArgs e)
        {
            bool durum = true;
            Urun urun = sender as Urun;
            MessageBox.Show("Sipariş geçildi.\r\nSipariş edilen ürün: " + urun.Ad + "\r\nSipariş miktarı: " + e.SiparisMiktari);
            urun.StokMiktari += e.SiparisMiktari;
            return durum;
        }

        private void Urunler()
        {
            Urun Kitap = new("Kitap", 97.75M, 25, 10);
            Urun Dvd = new("DVD", 49.95M, 15, 5);
            Urun Oyuncak = new("Oyuncak", 125M, 20, 10);

            // Olaya abone etme
            Kitap.StokAzaldi += UrunStoguAzaldi;
            Dvd.StokAzaldi += UrunStoguAzaldi;
            Oyuncak.StokAzaldi += UrunStokAzaldi;

            liste = new() { Kitap, Dvd, Oyuncak };
        }

        private bool UrunStokAzaldi(object? sender, UrunEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void ListeyiGuncelle()
        {
            lstUrun.Items.Clear();
            foreach (Urun urun in liste)
                lstUrun.Items.Add(urun);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ListeyiGuncelle();
        }

        private void lstUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            Urun urun = liste[lstUrun.SelectedIndex];
            txtAd.Text = urun.Ad;
            nudFiyat.Value = urun.BirimFiyat;
            Selected = lstUrun.SelectedIndex;
        }

        private void btnSat_Click(object sender, EventArgs e)
        {
            liste[Selected].StokMiktari -= (int)nudMiktar.Value;
            ListeyiGuncelle();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            liste[Selected].StokMiktari += (int)nudMiktar.Value;
            ListeyiGuncelle();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            liste[Selected].StokMiktari = (int)nudMiktar.Value;
            ListeyiGuncelle();
        }
    }
}

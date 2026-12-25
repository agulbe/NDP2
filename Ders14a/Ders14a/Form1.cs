namespace Ders14a
{
    public partial class Form1 : Form
    {
        MyList<Urun> liste = new();
        public Form1()
        {
            InitializeComponent();
            liste.YeniUrunEklendi += YeniUrunEklendi;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Urun urun = new(txtAd.Text, nudFiyat.Value, nudMiktar.Value);
            // urun.YeniUrunEklendi += YeniUrunEklendi;
            liste.Add(urun);
        }

        private void YeniUrunEklendi(object? sender, YeniUrunEventArgs e)
        {

            Urun urun = sender as Urun;
            string? mesaj = @$"
Yeni ürün eklendi
Ürün adı: {urun.Ad}
Stok Değeri: {e.StokDegeri}
";
            MessageBox.Show(mesaj, "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

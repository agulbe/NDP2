namespace Ders13a
{
    public partial class Form1 : Form
    {
        Dosya dosya;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dosya = new() { Ad = "merhaba.txt", Boyut = 2047L, Erisim = DateTime.Now };
            dosya.DosyaOzelligiDegisti += dosyaOzelligiDegisti;

            txtAd.Text = dosya.Ad;
            txtBoyut.Text = dosya.Boyut.ToString();
            dtpErisim.Value = dosya.Erisim;
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            dosya.Ad = txtAd.Text;
            dosya.Boyut = long.Parse(txtBoyut.Text);
            dosya.Erisim = dtpErisim.Value;
        }

        private void dosyaOzelligiDegisti(object? sender, BildirEventArgs e)
        {
            MessageBox.Show("Değişen özellik: " + e.Ozellik
                + "\r\nEski değeri: " + e.OncekiDeger
                + "\r\nYeni değeri: " + e.YeniDeger, "DİKKAT",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void chkBildir_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBildir.Checked)
                dosya.DosyaOzelligiDegisti -= dosyaOzelligiDegisti;
            else
                dosya.DosyaOzelligiDegisti += dosyaOzelligiDegisti;
        }
    }
}

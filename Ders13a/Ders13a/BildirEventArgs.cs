namespace Ders13a
{
    public class BildirEventArgs : EventArgs
    {
        public string? Ozellik { get; set; }
        public object? OncekiDeger { get; set; }
        public object? YeniDeger { get; set; }

        public BildirEventArgs(string? ozellik, object? eski, object? yeni)
        {
            Ozellik = ozellik;
            OncekiDeger = eski;
            YeniDeger = yeni;
        }
    }
}

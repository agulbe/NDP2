namespace Ders18b
{
    internal interface IArabasiOlabilir
    {
        public string? Araba { get; set; }
        public decimal KrediCek(decimal talep);
    }
}

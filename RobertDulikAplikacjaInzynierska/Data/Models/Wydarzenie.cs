namespace RobertDulikAplikacjaInzynierska.Data.Models
{
    public class Wydarzenie //30.12.2026 uniwersalna krotka do przetwarzania nowości
    {
        public string? Imie { get; set; }
        public string? Nazwisko { get; set; }
        public DateTime Data { get; set; }
        public string? Typ { get; set; }
        public string? TytulPracy { get; set; }
        public int? idPracy { get; set; }
        public string? Kontent { get; set; }
    }
}

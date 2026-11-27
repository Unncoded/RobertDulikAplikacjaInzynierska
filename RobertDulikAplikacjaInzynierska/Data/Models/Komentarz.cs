namespace RobertDulikAplikacjaInzynierska.Data.Models
{
    public class Komentarz
    {
        public int Id { get; set; }

        public int WersjaPracyId { get; set; }

        public string Zawartosc { get; set; } = string.Empty;

        public DateTime DataWprowadzenia { get; set; }
            = DateTime.UtcNow;

        public int? PromotorId { get; set; }

        public string? IndeksStudenta { get; set; }

        public WersjaPracy WersjaPracy { get; set; } = null!;

        public Promotor? Promotor { get; set; }

        public Student? Student { get; set; }
    }
}

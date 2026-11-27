using System.ComponentModel.DataAnnotations;
namespace RobertDulikAplikacjaInzynierska.Data.Models
{
    public class Praca
    {
        public int Id { get; set; }
        [Required]
        public string IndeksStudenta { get; set; } = string.Empty;
        [Required]
        public string Tytul { get; set; } = string.Empty;
        public decimal? Ocena { get; set; }
        public bool Zaliczenie { get; set; }
        public bool Nowosci { get; set; }
        public int PromotorId { get; set; }
        // Relacje
        public Student Student { get; set; } = null!;
        public Promotor Promotor { get; set; } = null!;
        public ICollection<WersjaPracy> Wersje { get; set; }
            = new List<WersjaPracy>();
    }
}

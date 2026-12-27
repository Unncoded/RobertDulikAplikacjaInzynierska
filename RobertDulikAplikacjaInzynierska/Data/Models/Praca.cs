using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace RobertDulikAplikacjaInzynierska.Data.Models
{
    public class Praca
    {
        public int Id { get; set; }
        [Required]
        public string IndeksStudenta { get; set; } = string.Empty;
        [Required]
        public string Tytul { get; set; } = "Praca bez tytułu";
        public decimal? Ocena { get; set; } = 2;
        public bool Zaliczenie { get; set; } = false;
        public bool Nowosci { get; set; } = false;
        public string? PromotorId { get; set; } = "placeholder";
        public Student? Student { get; set; }
        public Promotor? Promotor { get; set; }
        public ICollection<WersjaPracy> Wersje { get; set; }
            = new List<WersjaPracy>();
    }
}

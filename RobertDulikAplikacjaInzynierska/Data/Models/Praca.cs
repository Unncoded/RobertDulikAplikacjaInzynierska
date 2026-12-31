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
        public float Ocena { get; set; } = 2;
        public bool Zaliczenie { get; set; } = false;
        public DateTime? DataOstatniejOceny { get; set; } = null;
        public string? StopienPracy {  get; set; }
        public string? PromotorId { get; set; } = null;
        public Student? Student { get; set; }
        public Promotor? Promotor { get; set; }
        public ICollection<WersjaPracy> Wersje { get; set; }
            = new List<WersjaPracy>();
        public string? GithubLink { get; set; } = string.Empty;
    }
}

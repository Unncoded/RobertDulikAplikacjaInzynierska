using System.ComponentModel.DataAnnotations;
namespace RobertDulikAplikacjaInzynierska.Data.Models
{
    public class Promotor
    {
        public int Id { get; set; }

        [Required]
        public string Imie { get; set; } = string.Empty;

        [Required]
        public string Nazwisko { get; set; } = string.Empty;

        public string? Mail { get; set; }

        public ICollection<Praca> Prace { get; set; }
            = new List<Praca>();
    }
}

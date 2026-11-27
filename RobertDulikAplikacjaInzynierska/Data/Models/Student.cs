using System.ComponentModel.DataAnnotations;
namespace RobertDulikAplikacjaInzynierska.Data.Models
{
    public class Student
    {
        [Key]
        public string Indeks { get; set; } = string.Empty;

        [Required]
        public string Imie { get; set; } = string.Empty;

        [Required]
        public string Nazwisko { get; set; } = string.Empty;

        public string? Mail { get; set; }

        public ICollection<Praca> Prace { get; set; }
            = new List<Praca>();
    }
}

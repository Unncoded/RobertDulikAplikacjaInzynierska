using System.ComponentModel.DataAnnotations;
namespace RobertDulikAplikacjaInzynierska.Data.Models
{
    public class Student
    {
        [Key]
        public string Indeks { get; set; } = string.Empty;
        [Required]
        public string Imie { get; set; } = string.Empty;
        public string? Nazwisko { get; set; }
        public string? Mail { get; set; }
        public string? TytulPracy { get; set; } = string.Empty;
        public List<Praca>? Prace { get; set; } = new List<Praca>(); //od 31.12.2026 student może mieć wiele prac, więc zmieniono na listę
    }
}

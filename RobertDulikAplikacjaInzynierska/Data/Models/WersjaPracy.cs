using System.ComponentModel.DataAnnotations;
namespace RobertDulikAplikacjaInzynierska.Data.Models
{
    public class WersjaPracy
    {
        public int Id { get; set; }
        [Required]
        public int NumerWersji { get; set; }
        public int PracaId { get; set; }
        public bool CzyPromotorWidzial { get; set; }
        public DateTime DataWprowadzenia { get; set; }
            = DateTime.UtcNow;
        [Required]
        public byte[] Plik { get; set; } = [];
        public string NazwaPliku { get; set; } = string.Empty;
        public string TypPliku { get; set; } = string.Empty;
        public Praca Praca { get; set; } = null!;
        public ICollection<Komentarz> Komentarze { get; set; }
            = new List<Komentarz>();
    }
}

using RobertDulikAplikacjaInzynierska.Data.Models;

namespace RobertDulikAplikacjaInzynierska.Services.Interfaces
{
    public interface IStudentService //nienaturalne ale poprawne wzorce muszą być
    {
        Task DodajStudenta(Student student, string tytulPracy, string? stopienPracy);
        Task DodajStudenta(Student student, string tytulPracy, string idpromotora, string? stopienPracy);
        Task<List<Student>> PobierzStudentow();
        Task<List<Student>> PobierzStudentow(string idpromotora);
        Task<Student?> PobierzStudenta(string indeks);
        Task DodajWersje(WersjaPracy wersja, int idpracy);
        Task<WersjaPracy?> PobierzWersje(int id);
        Task DodajKomentarzWersjiJakoPromotor(int id, string idprom, string kontent);
        Task DodajKomentarzWersjiJakoStudent(int id, string idprom, string kontent);
        Task PrzepiszStudenta(string indeks, string idpromotora);
        Task DodajPraceStudentowi(string indeks, string tytulPracy, string idProm, string? StopienPracy);
        Task<List<Praca>> PobierzPracePromotora(string idpromotora);
        Task<Praca> PobierzCalaPrace(int idPracy);
    }
}
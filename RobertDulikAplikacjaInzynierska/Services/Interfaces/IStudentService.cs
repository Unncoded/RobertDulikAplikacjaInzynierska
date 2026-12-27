using RobertDulikAplikacjaInzynierska.Data.Models;

namespace RobertDulikAplikacjaInzynierska.Services.Interfaces
{
    public interface IStudentService //nienaturalne ale poprawne wzorce muszą być
    {
        Task DodajStudenta(Student student);
        Task DodajStudenta(Student student, string idpromotora);
        Task<List<Student>> PobierzStudentow();
        Task<List<Student>> PobierzStudentow(string idpromotora);
        Task<Student?> PobierzStudenta(string indeks);
        Task DodajWersje(WersjaPracy wersja, string indeks);
        Task<WersjaPracy?> PobierzWersje(int id);
        Task DodajKomentarzWersji(int id, string kontent);
        Task PrzepiszStudenta(string indeks, string idpromotora);
    }
}
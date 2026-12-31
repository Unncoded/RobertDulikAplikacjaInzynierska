using RobertDulikAplikacjaInzynierska.Data.Models;
using static RobertDulikAplikacjaInzynierska.Services.PromotorService;

namespace RobertDulikAplikacjaInzynierska.Services.Interfaces
{
    public interface IPromotorService
    {
        Task<Promotor?> PobierzPromotora(string idpromotora);
        Task DodajPromotora(Promotor promotor);
        Task<List<Wydarzenie>> PrzejrzyjWydarzenia(List<int> IdPracDyplomowych, string rola);
        Task OcenPrace(int idPracy, float ocena);
        Task OflagujJakoZobaczone(int idPracy);
    }
}

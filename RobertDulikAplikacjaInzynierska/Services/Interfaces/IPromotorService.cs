using RobertDulikAplikacjaInzynierska.Data.Models;

namespace RobertDulikAplikacjaInzynierska.Services.Interfaces
{
    public interface IPromotorService
    {
        Task<Promotor?> PobierzPromotora(string idpromotora);
        Task DodajPromotora(Promotor promotor);
    }
}

using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace RobertDulikAplikacjaInzynierska.Services
{
    public class PromotorService: IPromotorService
    {
        private readonly ApplicationDbContext _context;
        public PromotorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DodajPromotora(Promotor promotor) //tylko tyle ponieważ nie trzeba dawać 4 warstw pracy dyplomowej jak u studenta
        {
            _context.Add(promotor);
            await _context.SaveChangesAsync(); //oczekiwanie aż framework zrobi swoje
        }

        public async Task<Promotor?> PobierzPromotora(string idpromotora)
        {
            return await _context.Promotorzy
                .Include(p => p.Prace)
                .FirstOrDefaultAsync(p => p.Id == idpromotora);
        }
    }
}

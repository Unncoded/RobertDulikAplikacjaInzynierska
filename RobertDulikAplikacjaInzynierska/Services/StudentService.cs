using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace RobertDulikAplikacjaInzynierska.Services
{
    public class StudentService : IStudentService
    //wzięte z microsoftu a nie AI!
    //https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0&tabs=visual-studio
    {
        private readonly ApplicationDbContext _context; 

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DodajStudenta(Student student) //wersja studenta jeszcze bez promotora
        {
            Student NowyStudent = student;
            Praca NowaPraca = new Praca
            {
                Student = NowyStudent,
                Tytul = student.TytulPracy,
                IndeksStudenta = student.Indeks,
                PromotorId = "222222"
            };
            NowyStudent.Praca = NowaPraca;
            WersjaPracy PierwszaWersja = new WersjaPracy
            {
                NumerWersji = 1,
                CzyPromotorWidzial = false,
                Praca = NowaPraca
            };
            _context.Studenci.Add(NowyStudent); //tak wyglada dodawanie studenta do bazy danych
            _context.Prace.Add(NowaPraca);
            _context.WersjePracy.Add(PierwszaWersja);

            await _context.SaveChangesAsync(); //oczekiwanie aż framework zrobi swoje
        }

        public async Task DodajStudenta(Student student, string idpromotora)
        {
            Student NowyStudent = student;
            Praca NowaPraca = new Praca
            {
                Student = NowyStudent,
                Tytul = student.TytulPracy,
                IndeksStudenta = student.Indeks,
                PromotorId = idpromotora
                // dodac promotora jak zrobimy logowanie
            };
            NowyStudent.Praca = NowaPraca;
            WersjaPracy PierwszaWersja = new WersjaPracy
            {
                NumerWersji = 1,
                CzyPromotorWidzial = false,
                Praca = NowaPraca
                
            };

            _context.Studenci.Add(NowyStudent); //tak wyglada dodawanie studenta do bazy danych
            _context.Prace.Add(NowaPraca);
            _context.WersjePracy.Add(PierwszaWersja);

            await _context.SaveChangesAsync(); //oczekiwanie aż framework zrobi swoje
        }

        // coś takiego nawet ja umiem napisać naturalnie
        public async Task<List<Student>> PobierzStudentow()
        {
            var studenci = await _context.Studenci.ToListAsync(); //pobranie studentów z bazy danych
            return studenci;
        }

        public async Task<List<Student>> PobierzStudentow(string idpromotora) //studenci danego promotora
        {
            var studenci = await _context.Studenci
                .Include(s => s.Praca)
                .ThenInclude(p => p!.Wersje)
                .ThenInclude(w => w.Komentarze)
                .Where(s => s.Praca != null && s.Praca.PromotorId == idpromotora)
                .ToListAsync();

            return studenci;
        }
        public async Task<Student?> PobierzStudenta(string indeks) //jeden student //Wbudowany copilot dołożył inlcude prac i wersji
        {
            return await _context.Studenci
                .Include(s => s.Praca)
                .ThenInclude(p => p!.Wersje)
                .ThenInclude(k => k.Komentarze)
                .FirstOrDefaultAsync(s => s.Indeks == indeks);
        }

        public async Task DodajWersje(WersjaPracy wersja, string indeks) //wbudowany copilot naprawił połączenia bazy
        {
            var student = await _context.Studenci
                .Include(s => s.Praca)
                .ThenInclude(p => p!.Wersje)
                .FirstOrDefaultAsync(s => s.Indeks == indeks);
            if (student?.Praca is null)
            {
                throw new InvalidOperationException($"Nie znaleziono pracy studenta o indeksie {indeks}.");
            }

            wersja.Praca = student.Praca;
            wersja.PracaId = student.Praca.Id;
            wersja.NumerWersji = student.Praca.Wersje.Count == 0
                ? 1
                : student.Praca.Wersje.Max(w => w.NumerWersji) + 1;
            wersja.DataWprowadzenia = DateTime.Now;
            wersja.CzyPromotorWidzial = false;

            _context.WersjePracy.Add(wersja);
            await _context.SaveChangesAsync();
        }

        //https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads?view=aspnetcore-10.0
        public async Task<WersjaPracy?> PobierzWersje(int id)
        {
           var wersja = await _context.WersjePracy.FirstOrDefaultAsync(w => w.Id == id);
            return wersja;
        }

        public async Task DodajKomentarzWersji(int id, string kontent)
        {
            WersjaPracy? wersja = await _context.WersjePracy.Include(i => i.Komentarze).FirstOrDefaultAsync(i => i.Id == id);
            var NowyKomentarz = new Komentarz
            {
                WersjaPracy = wersja,
                WersjaPracyId = id,
                Zawartosc = kontent
                //dane uzytkownika dodam jak zrobie logowanie
            };
            await _context.SaveChangesAsync();

        }

        public async Task PrzepiszStudenta(string indeks, string idpromotora)
        {
            Student? student = await _context.Studenci
                .Include(s => s.Praca)
                .ThenInclude(p => p!.Wersje)
                .ThenInclude(k => k.Komentarze)
                .FirstOrDefaultAsync(s => s.Indeks == indeks);
           student?.Praca?.PromotorId = idpromotora;
           student?.Praca?.Promotor = await _context.Promotorzy.FirstOrDefaultAsync(p => p.Id == idpromotora);
           Promotor? promotor = await _context.Promotorzy.Include(p => p.Prace).FirstOrDefaultAsync(p => p.Id == idpromotora);
           promotor?.Prace.Add(student?.Praca);
           await _context.SaveChangesAsync();
        }
    }
}
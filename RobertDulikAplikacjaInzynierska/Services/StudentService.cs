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

        public async Task DodajStudenta(Student student, string tytulPracy, string? stopienPracy) //wersja studenta jeszcze bez promotora
        {
            Student NowyStudent = student;
            Praca NowaPraca = new Praca
            {
                Student = NowyStudent,
                Tytul = tytulPracy,
                IndeksStudenta = student.Indeks,
                PromotorId = "222222",
                StopienPracy = stopienPracy
            };
            NowyStudent.Prace?.Append(NowaPraca);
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

        public async Task DodajStudenta(Student student, string tytulPracy, string idpromotora, string? stopienPracy)
        {
            Student NowyStudent = student;
            Praca NowaPraca = new Praca
            {
                Student = NowyStudent,
                Tytul = tytulPracy,
                IndeksStudenta = student.Indeks,
                PromotorId = idpromotora,
                StopienPracy = stopienPracy
            };
            NowyStudent.Prace?.Append( NowaPraca);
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
        public async Task<List<Student>> PobierzStudentow()
        {
            var studenci = await _context.Studenci.Include(s => s.Prace).ToListAsync(); //pobranie studentów z bazy danych
            return studenci;
        }

        public async Task<List<Student>> PobierzStudentow(string idpromotora) //studenci danego promotora
        {
            var studenci = await _context.Studenci
                .Include(s => s.Prace)
                .ThenInclude(p => p!.Wersje)
                .ThenInclude(w => w.Komentarze)
                //.Where(s => s.Praca != null && s.Praca.PromotorId == idpromotora)
                .Where(s => s.Prace.Any(p => p.PromotorId == idpromotora))
                .ToListAsync();

            return studenci;
        }

        public async Task<List<Praca>> PobierzPracePromotora(string idpromotora) //wiele prac
        {
            var prace = await _context.Prace/*.Include(p => p.Wersje).ThenInclude(w => w.Komentarze)*/.Include(p => p.Student)
                .Where(p => p.PromotorId == idpromotora).ToListAsync();
            return prace;
        }

        public async Task<Praca?> PobierzCalaPrace(int idPracy) //wszystko o jednej pracy
        {
           Praca? temp = await _context.Prace.Include(p => p.Student).Include(p => p.Promotor).Include(p => p.Wersje).ThenInclude(w => w.Komentarze).Where(p => p.Id == idPracy).FirstOrDefaultAsync();
           return temp;
        }
        public async Task<Student?> PobierzStudenta(string indeks) //jeden student //Wbudowany copilot dołożył inlcude prac i wersji
        {
            return await _context.Studenci
                   .Include(s => s.Prace)
                   .ThenInclude(p => p!.Wersje)
                   .ThenInclude(w => w.Komentarze)
                   .ThenInclude(k => k.Promotor)
                   .FirstOrDefaultAsync(s => s.Indeks == indeks);
        }

        public async Task DodajWersje(WersjaPracy wersja, int idpracy) 
        {
            //wczesny grudzień, wbudowany copilot naprawił połączenia bazy 
            //31.12.2026 przerobiono na przyjmowanie pracy a nie studenta
            Praca? praca = await _context.Prace
                    .Include(p => p.Wersje)
                    .ThenInclude(w => w.Komentarze)
                    .FirstOrDefaultAsync(p => p.Id == idpracy);

            wersja.Praca = praca;
            wersja.PracaId = idpracy;
            if(praca.Wersje.Count > 0)
            {
                wersja.NumerWersji = praca.Wersje.Max(w => w.NumerWersji) + 1;
            }
            else
            {
                wersja.NumerWersji = 1;
            }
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

        public async Task DodajKomentarzWersjiJakoPromotor(int id, string idprom, string kontent)
        {
            WersjaPracy? wersja = await _context.WersjePracy.Include(i => i.Komentarze).FirstOrDefaultAsync(i => i.Id == id);
            var NowyKomentarz = new Komentarz
            {
                WersjaPracy = wersja,
                WersjaPracyId = id,
                Zawartosc = kontent,
                PromotorId = idprom,
                Promotor = await _context.Promotorzy.FirstOrDefaultAsync(p => p.Id == idprom),
                IndeksStudenta = null,
                RolaPiszacego = "promotor"
            };
            _context.Komentarze.Add(NowyKomentarz);
            await _context.SaveChangesAsync();

        }

        public async Task DodajKomentarzWersjiJakoStudent(int id, string indeks, string kontent)
        {
            WersjaPracy? wersja = await _context.WersjePracy.Include(i => i.Komentarze).FirstOrDefaultAsync(i => i.Id == id);
            var NowyKomentarz = new Komentarz
            {
                WersjaPracy = wersja,
                WersjaPracyId = id,
                Zawartosc = kontent,
                IndeksStudenta = indeks,
                Student = await _context.Studenci.FirstOrDefaultAsync(p => p.Indeks == indeks),
                PromotorId = null,
                RolaPiszacego = "student"
            };
            _context.Komentarze.Add(NowyKomentarz);
            await _context.SaveChangesAsync();

        }
        public async Task DodajPraceStudentowi(string indeks, string TytulPracy, string IdProm, string? StopienPracy)
        {
            Student student = await _context.Studenci.Where(s => s.Indeks == indeks).FirstOrDefaultAsync();
            var nowaPraca = new Praca
            {
                Tytul = TytulPracy,
                Student = student,
                IndeksStudenta = student.Indeks,
                PromotorId = IdProm,
                Promotor = await _context.Promotorzy.Where(p => p.Id == IdProm).FirstOrDefaultAsync(),
                StopienPracy = StopienPracy
            };
            WersjaPracy PierwszaWersja = new WersjaPracy
            {
                NumerWersji = 1,
                CzyPromotorWidzial = false,
                Praca = nowaPraca
            };
            nowaPraca.Wersje.Append(PierwszaWersja);
            _context.Prace.Add(nowaPraca);
            _context.WersjePracy.Add(PierwszaWersja);

            await _context.SaveChangesAsync();
        }

        //obecnie nieuzywane
        public async Task PrzepiszStudenta(string indeks, string idpromotora)
        {
           
            /*Student? student = await _context.Studenci
                .Include(s => s.Praca)
                .ThenInclude(p => p!.Wersje)
                .ThenInclude(k => k.Komentarze)
                .FirstOrDefaultAsync(s => s.Indeks == indeks);
           student?.Praca?.PromotorId = idpromotora;
           student?.Praca?.Promotor = await _context.Promotorzy.FirstOrDefaultAsync(p => p.Id == idpromotora);
           Promotor? promotor = await _context.Promotorzy.Include(p => p.Prace).FirstOrDefaultAsync(p => p.Id == idpromotora);
           promotor?.Prace.Add(student?.Praca);
           await _context.SaveChangesAsync();*/
        }
    }
}
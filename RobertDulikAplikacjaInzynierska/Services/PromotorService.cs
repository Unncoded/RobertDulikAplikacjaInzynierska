using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;
using System.ComponentModel;

namespace RobertDulikAplikacjaInzynierska.Services
{
    public class PromotorService: IPromotorService
    {
        private readonly ApplicationDbContext _context;
        private readonly IStudentService _studentService;
        public PromotorService(ApplicationDbContext context, IStudentService studentservice)
        {
            _context = context;
            _studentService = studentservice;
        }
        public async Task<List<Wydarzenie>> PrzejrzyjWydarzenia(List<int> IdPracDyplomowych, string rola)
        {
            List<Wydarzenie>? aktualnosci = new List<Wydarzenie>();
            List<Praca>? prace = new List<Praca>();
            var miesiacTemu = DateTime.Now.AddMonths(-1);
            foreach (int id in IdPracDyplomowych)
            {
                prace.Add(await _studentService.PobierzCalaPrace(id));
            }
            if (rola == "promotor")
            {
                foreach (Praca obecnaPraca in prace)
                {
                    foreach (WersjaPracy wersja in obecnaPraca.Wersje.Reverse()) //schodzimy za bardzo w przeszłość
                    {
                        if (wersja.DataWprowadzenia < miesiacTemu)
                        { break; }
                        else
                        {
                            aktualnosci.Add(new Wydarzenie
                            {
                                Data = wersja.DataWprowadzenia,
                                Imie = obecnaPraca?.Student?.Imie,
                                Nazwisko = obecnaPraca?.Student?.Nazwisko,
                                Typ = "nowa wersja pracy",
                                TytulPracy = obecnaPraca?.Tytul,
                                idPracy = obecnaPraca?.Id
                            });
                            foreach (Komentarz kom in wersja.Komentarze.Reverse())
                            {
                                if (kom.DataWprowadzenia < miesiacTemu)
                                { break; }
                                else if (kom.RolaPiszacego == "student")
                                {
                                    aktualnosci.Add(new Wydarzenie
                                    {
                                        Data = kom.DataWprowadzenia,
                                        Imie = obecnaPraca?.Student?.Imie,
                                        Nazwisko = obecnaPraca?.Student?.Nazwisko,
                                        Typ = "nowy komentarz",
                                        Kontent = kom.Zawartosc,
                                        TytulPracy = obecnaPraca?.Tytul,
                                        idPracy = obecnaPraca?.Id
                                    });
                                }
                            }
                        }
                    }
                }
                aktualnosci.Sort((x, y) => DateTime.Compare(y.Data, x.Data)); //odwrócenie kolejności może pomóc*/
            }
            else if (rola == "student")
            {
                foreach (Praca obecnaPraca in prace)
                {
                    if (obecnaPraca.Zaliczenie == true && (obecnaPraca?.Ocena >= 2.5))
                    {
                        aktualnosci.Add(new Wydarzenie
                        {
                            Data = (DateTime)obecnaPraca?.DataOstatniejOceny,
                            Imie = obecnaPraca?.Promotor?.Imie,
                            Nazwisko = obecnaPraca?.Promotor?.Nazwisko,
                            TytulPracy = obecnaPraca?.Tytul,
                            Typ = "promotor zalica prace",
                            idPracy = obecnaPraca?.Id,
                            Kontent = "Ocena: " + obecnaPraca?.Ocena.ToString()
                        });
                    }
                    foreach (WersjaPracy wersja in obecnaPraca.Wersje.Reverse()) //schodzimy za bardzo w przeszłość
                    {
                        if (wersja.DataWprowadzenia < miesiacTemu)
                        { break; }
                        else if (wersja.CzyPromotorWidzial == true && wersja.KiedyPromotorWidzial != null)
                        {
                            if (wersja.KiedyPromotorWidzial > miesiacTemu)
                            {
                                aktualnosci.Add(new Wydarzenie
                                {
                                    Data = (DateTime)wersja.KiedyPromotorWidzial,
                                    Imie = obecnaPraca?.Promotor?.Imie,
                                    Nazwisko = obecnaPraca?.Promotor?.Nazwisko,
                                    TytulPracy = obecnaPraca?.Tytul,
                                    Typ = "promotor zobaczyl wersje",
                                    idPracy = obecnaPraca?.Id
                                });
                            }
                        }
                        else
                        {
                            foreach (Komentarz kom in wersja.Komentarze.Reverse())
                            {
                                if (kom.DataWprowadzenia < miesiacTemu)
                                { break; }
                                else if (kom.RolaPiszacego == "promotor")
                                {
                                    aktualnosci.Add(new Wydarzenie
                                    {
                                        Data = kom.DataWprowadzenia,
                                        Imie = kom?.Promotor?.Imie,
                                        Nazwisko = kom?.Promotor?.Nazwisko,
                                        Typ = "nowy komentarz od promotora",
                                        Kontent = kom?.Zawartosc,
                                        TytulPracy = obecnaPraca?.Tytul,
                                        idPracy = obecnaPraca?.Id
                                    });
                                }
                            }
                        }
                    }

                }
                aktualnosci.Sort((x, y) => DateTime.Compare(y.Data, x.Data)); //odwrócenie kolejności może pomóc*
            }
            return aktualnosci;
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

        public async Task OcenPrace(int idPracy, float ocena)
        {
            var praca = await _context.Prace.FirstOrDefaultAsync(p => p.Id == idPracy);
           
            if(ocena >= 2.75)
            {
                praca.Ocena = ocena;
                praca.Zaliczenie = true;
                praca.DataOstatniejOceny = DateTime.Now;
            }
            await _context.SaveChangesAsync();
        }
        public async Task OflagujJakoZobaczone(int idPracy)
        {
            var praca = await _context.Prace.FirstOrDefaultAsync(p => p.Id == idPracy);
            foreach (var wersja in praca.Wersje)
            {
                if (wersja.CzyPromotorWidzial != true)
                {
                    wersja.CzyPromotorWidzial = true;
                    wersja.KiedyPromotorWidzial = DateTime.Now;
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}

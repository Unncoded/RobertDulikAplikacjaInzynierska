using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;

namespace RobertDulikAplikacjaInzynierska.Pages.promotor
{
    public class StudentModel : PageModel
    {
        private readonly IStudentService _studentService;
        public Student? Student { get; set; }
        [BindProperty]
        public IFormFile? Plik { get; set; }
        public string? KomentarzTemp { get; set; }
        public int NumerNowejWersji => (Student?.Praca?.Wersje.Count ?? 0) + 1;
        public WersjaPracy? wersjaTemp = null;

        public StudentModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> OnGetAsync(string indeks)
        {
            Student = await _studentService.PobierzStudenta(indeks);
            return Student is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAsync(string indeks) //wbudowany copilot naprawił połączenia bazy danych
        {
            Student = await _studentService.PobierzStudenta(indeks);
            if (Student is null)
            {
                return NotFound();
            }

            if (Plik is null || Plik.Length == 0)
            {
                ModelState.AddModelError(nameof(Plik), "Nic nie podajesz!");
                return Page();
            }

            // await FileUpload.FormFile.CopyToAsync(memoryStream);
            await using var stream = new MemoryStream();
            await Plik.CopyToAsync(stream);
            await _studentService.DodajWersje(
                new WersjaPracy { Plik = stream.ToArray(), NazwaPliku = Plik.FileName, TypPliku = Plik.ContentType },
                indeks);

            return RedirectToPage("/promotor/Student", new { indeks });
        }

        //https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads?view=aspnetcore-10.0
        public async Task<IActionResult> OnGetPobierzAsync(int id) //napisane ręcznie
        {
            var wersja = await _studentService.PobierzWersje(id);
            if (wersja is not null)
            {
                return File(wersja.Plik, wersja.TypPliku, wersja.NazwaPliku);
            }
            else return null;
        }

        public async Task<IActionResult> OnPostKomentarzAsync(int id)
        {
            if (KomentarzTemp != null)
            {
                await _studentService.DodajKomentarzWersji(id, KomentarzTemp);
            }
            return Page();
        }
    }
}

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
        public int NumerNowejWersji => (Student?.Praca?.Wersje.Count ?? 0) + 1;

        public StudentModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> OnGetAsync(string indeks)
        {
            Student = await _studentService.PobierzStudenta(indeks);
            return Student is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAsync(string indeks)
        {
            Student = await _studentService.PobierzStudenta(indeks);
            if (Student is null)
            {
                return NotFound();
            }

            if (Plik is null || Plik.Length == 0)
            {
                ModelState.AddModelError(nameof(Plik), "Wybierz plik pracy.");
                return Page();
            }

            await using var stream = new MemoryStream();
            await Plik.CopyToAsync(stream);
            await _studentService.DodajWersje(
                new WersjaPracy { Plik = stream.ToArray() },
                indeks);

            return RedirectToPage("/promotor/Student", new { indeks });
        }
    }
}

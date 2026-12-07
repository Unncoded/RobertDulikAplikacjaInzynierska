using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;

namespace RobertDulikAplikacjaInzynierska.Pages.promotor
{
    public class DodajStudentaModel : PageModel
    {
        private IStudentService _studentService;

        [BindProperty]
        public Student Student { get; set; } = new Student();
        public DodajStudentaModel(IStudentService studentService) //musimy podłączyć service, normalne 
        {
            _studentService = studentService;
        }
        public void OnGet()
        {

        }
        //https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0&tabs=visual-studio
        public async Task<IActionResult> OnPostAsync() 
        {
            if (!ModelState.IsValid)
                return Page();
            await _studentService.DodajStudenta(Student);
            return RedirectToPage("/promotor/studenci");
        }
    }
}

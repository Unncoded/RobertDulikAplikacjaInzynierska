using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;
namespace RobertDulikAplikacjaInzynierska.Pages.promotor
{
    public class DodajStudentaModel : PageModel
    {
        private IStudentService _studentService;
        private UserManager<ApplicationUser> _userManager;

        [BindProperty]
        public Student Student { get; set; } = new Student();
        public DodajStudentaModel(IStudentService studentService, UserManager<ApplicationUser> manager) //musimy podłączyć service, normalne 
        {
            _studentService = studentService;
            _userManager = manager;
        }
        public void OnGet()
        {

        }
        //https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0&tabs=visual-studio
        public async Task<IActionResult> OnPostAsync() 
        {
            var userdata = await _userManager.GetUserAsync(User);
            if (!ModelState.IsValid)
                return Page();
            if (await _studentService.PobierzStudenta(Student.Indeks) == null) {
                await _studentService.DodajStudenta(Student, userdata.IdProm);
                return RedirectToPage("/promotor/studenci");
            }
            else {
                await _studentService.PrzepiszStudenta(Student.Indeks, userdata.IdProm);
                return RedirectToPage("/promotor/studenci");
            }
        }
    }
}

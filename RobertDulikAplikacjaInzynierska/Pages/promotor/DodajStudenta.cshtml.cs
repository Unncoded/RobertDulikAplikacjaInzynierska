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
        private readonly SignInManager<ApplicationUser> _signInManager;

        [BindProperty]
        public Student Student { get; set; } = new Student();
        [BindProperty]
        public string? tytulPracy { get; set; }
        [BindProperty]
        public string? stopienPracy { get; set; }
        public DodajStudentaModel(IStudentService studentService, UserManager<ApplicationUser> manager, SignInManager<ApplicationUser> signInManager) //musimy podłączyć service, normalne 
        {
            _studentService = studentService;
            _userManager = manager;
            _signInManager = signInManager;
        }
        public void OnGet()
        {

        }
        //https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0&tabs=visual-studio
        public async Task<IActionResult> OnPostAsync() 
        {
            if (_signInManager.IsSignedIn(User) && User.IsInRole("promotor"))
            {
                var userdata = await _userManager.GetUserAsync(User);
                if (!ModelState.IsValid)
                    return Page();
                if (await _studentService.PobierzStudenta(Student.Indeks) == null)
                {
                    await _studentService.DodajStudenta(Student, tytulPracy, userdata.IdProm, stopienPracy);
                    return RedirectToPage("/promotor/studenci");
                }
                else
                {
                    //dodaj nowa prace do studenta
                    await _studentService.DodajPraceStudentowi(Student.Indeks, tytulPracy, userdata.IdProm, stopienPracy);
                    return RedirectToPage("/promotor/studenci");
                }
            }
            else
            {
                return RedirectToPage("/Index");
            }
        }
    }
}

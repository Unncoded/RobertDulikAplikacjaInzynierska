using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;

namespace RobertDulikAplikacjaInzynierska.Pages.promotor
{
    public class studenciModel : PageModel
    {
        private IStudentService _studentService;
        private UserManager<ApplicationUser> _userManager;
        private SignInManager<ApplicationUser> _signInManager;
        public List<Praca>? prace = new List<Praca>();
        public Student? student = null;
        public studenciModel(IStudentService studentService, UserManager<ApplicationUser> Manager, SignInManager<ApplicationUser> signinmanager) //musimy podłączyć service
        {
            _studentService = studentService;
            _userManager = Manager;
            _signInManager = signinmanager;
        }
        public async Task OnGetAsync()
        {
            if (_signInManager.IsSignedIn(User) && User.IsInRole("promotor"))
            { 
                var userdata = await _userManager.GetUserAsync(User);
                prace = await _studentService.PobierzPracePromotora(userdata.IdProm);
            }
            else if (_signInManager.IsSignedIn(User) && User.IsInRole("student"))
            {
                var userdata = await _userManager.GetUserAsync(User);
                student = await _studentService.PobierzStudenta(userdata.Indeks);
            }
        }
    }
}

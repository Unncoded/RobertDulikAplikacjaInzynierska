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
        public List<Student> Studenci { get; set; } = new List<Student>();
        public studenciModel(IStudentService studentService, UserManager<ApplicationUser> Manager) //musimy podłączyć service
        {
            _studentService = studentService;
            _userManager = Manager;
        }
        public async Task OnGetAsync()
        {
            var userdata = await _userManager.GetUserAsync(User);
            Studenci = await _studentService.PobierzStudentow(userdata.IdProm); //mogło pochodzić z autosugestii copilota
        }
    }
}

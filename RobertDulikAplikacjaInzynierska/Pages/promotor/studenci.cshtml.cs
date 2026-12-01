using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;

namespace RobertDulikAplikacjaInzynierska.Pages.promotor
{
    public class studenciModel : PageModel
    {
        private IStudentService _studentService;

        public List<Student> Studenci { get; set; } = new List<Student>();
        public studenciModel(IStudentService studentService) //musimy podłączyć service
        {
            _studentService = studentService;
        }
        public async Task OnGetAsync()
        {
            Studenci = await _studentService.PobierzStudentow(); //mogło pochodzić z autosugestii copilota
        }
    }
}

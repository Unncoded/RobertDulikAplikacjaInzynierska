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
        public List<Student> OnGetAsync()
        {
            Studenci = _studentService.PobierzStudentow().Result; //pobranie studentów z bazy danych
            return Studenci;
        }
    }
}

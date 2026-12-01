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
        public StudentModel(IStudentService studentService)
        {
            _studentService = studentService;
        }
        public async Task<IActionResult> OnGetAsync(string indeks)
        {
            Student = await _studentService.PobierzStudenta(indeks);
            return Page();
        }
    }
}

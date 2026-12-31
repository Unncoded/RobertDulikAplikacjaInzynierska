using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Logging;
using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RobertDulikAplikacjaInzynierska.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IPromotorService _promotorService;
        private readonly IStudentService _studentService;
        public List<Wydarzenie> wydarzenia { get; set; } = new();
        public List<Praca>? prace { get; set; }
        public Student? student { get; set; }
        public ApplicationUser? userdata { get; set; }
        public IndexModel(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            IPromotorService promotorService,
            IStudentService studentService)
        {
            _userManager = userManager;
            _userStore = userStore;
            _signInManager = signInManager;
            _promotorService = promotorService;
            _studentService = studentService;
        }
        public async Task OnGetAsync()
        {
            if (_signInManager.IsSignedIn(User))
            {
                userdata = await _userManager.GetUserAsync(User);
                if (User.IsInRole("promotor"))
                {
                    prace = await _studentService.PobierzPracePromotora(userdata?.IdProm);
                    var identyfikatory = new List<int>();
                    foreach (Praca dyplom in prace)
                    {
                        identyfikatory.Add(dyplom.Id);
                    }
                    wydarzenia = await _promotorService.PrzejrzyjWydarzenia(identyfikatory, "promotor");
                }
                else if (User.IsInRole("student"))
                {
                    student = await _studentService.PobierzStudenta(userdata?.Indeks);
                    var identyfikatory = new List<int>();
                    if (student?.Prace != null)
                    {
                        foreach (Praca dyplom in student.Prace)
                        {
                            identyfikatory.Add(dyplom.Id);
                        }
                    }
                    wydarzenia = await _promotorService.PrzejrzyjWydarzenia(identyfikatory, "student");
                }
            }
        }
    }
}
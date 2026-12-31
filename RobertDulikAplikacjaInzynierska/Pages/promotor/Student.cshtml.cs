using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;

namespace RobertDulikAplikacjaInzynierska.Pages.promotor
{
    public class StudentModel : PageModel
    {
        private readonly IStudentService _studentService;
        private readonly IPromotorService _promotorService;
        public Praca? praca { get; set; }
        [BindProperty]
        public IFormFile? Plik { get; set; }
        [BindProperty]
        public string? KomentarzTemp { get; set; }
        public int NumerNowejWersji => (praca?.Wersje.Count ?? 0) + 1;
        public WersjaPracy? wersjaTemp = null;
        public decimal? ocenaTemp = (decimal?)2.0;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        public ApplicationUser? userdata { get; set; }
        public StudentModel(IStudentService studentService, IPromotorService promotorService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _studentService = studentService;
            _promotorService = promotorService;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> OnGetAsync(int idPracy)
        {
            userdata = await _userManager.GetUserAsync(User);
            _promotorService.OflagujJakoZobaczone(idPracy);
            if (_signInManager.IsSignedIn(User) && ((userdata?.IdProm == praca?.PromotorId) || (userdata?.Indeks == praca?.IndeksStudenta)))
            { 
                praca = await _studentService.PobierzCalaPrace(idPracy); 
            }
            return praca is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAsync(int idPracy) //wbudowany copilot naprawił połączenia bazy danych
        {
            if(_signInManager.IsSignedIn(User) && ((userdata?.IdProm == praca?.PromotorId) || (userdata?.Indeks == praca?.IndeksStudenta)))
            {
                if (Plik is null || Plik.Length == 0)
                {
                    ModelState.AddModelError(nameof(Plik), "Nic nie podajesz!");
                    return Page();
                }

                // await FileUpload.FormFile.CopyToAsync(memoryStream);
                await using var stream = new MemoryStream();
                await Plik.CopyToAsync(stream);
                await _studentService.DodajWersje(
                    new WersjaPracy { Plik = stream.ToArray(), NazwaPliku = Plik.FileName, TypPliku = Plik.ContentType },
                    idPracy);
            }
            return RedirectToPage("/promotor/Student", new { idPracy });
        }

        //https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads?view=aspnetcore-10.0
        public async Task<IActionResult> OnGetPobierzAsync(int id) //napisane ręcznie
        {
            if (_signInManager.IsSignedIn(User) && ((userdata?.IdProm == praca?.PromotorId) || (userdata?.Indeks == praca?.IndeksStudenta)))
            {
                var wersja = await _studentService.PobierzWersje(id);
                if (wersja is not null)
                {
                    return File(wersja.Plik, wersja.TypPliku, wersja.NazwaPliku);
                }
                else return null;
            }
            else return null;
        }
        public async Task<IActionResult> OnPostZaliczAsync()
        {
            if (_signInManager.IsSignedIn(User) && (userdata?.IdProm == praca.PromotorId) && (User.IsInRole("promotor")));
            {
                await _promotorService.OcenPrace(praca.Id, (float)ocenaTemp);
            }
            return RedirectToPage(new { praca?.Id });
        }
        public async Task<IActionResult> OnPostKomentarzAsync(int id)
        {
            if (string.IsNullOrWhiteSpace(KomentarzTemp))
            {
                return RedirectToPage(new { praca?.Id });
            }
            if (_signInManager.IsSignedIn(User) && ((userdata?.IdProm == praca?.PromotorId) || (userdata?.Indeks == praca?.IndeksStudenta)))
            {
                if (User.IsInRole("promotor"))
                {
                    //checki w obenej klamerce po części pisał copilot w ramach szerszej kampanii naprawy rejestracji
                    var promotorId = userdata.IdProm;
                    Promotor promotor = null;
                    if (promotorId != null) { promotor = await _promotorService.PobierzPromotora(promotorId); }
                    if (promotor is null)
                    {
                        promotorId = userdata.Id;
                        promotor = await _promotorService.PobierzPromotora(promotorId);
                        if (promotor is null)
                        {
                            await _promotorService.DodajPromotora(new Promotor
                            {
                                Id = promotorId,
                                Imie = userdata.Name,
                                Nazwisko = userdata.Surname ?? string.Empty,
                                Mail = userdata.Email
                            });
                        }
                        userdata.IdProm = promotorId;
                        var updateResult = await _userManager.UpdateAsync(userdata);
                    }
                    await _studentService.DodajKomentarzWersjiJakoPromotor(id, promotorId, KomentarzTemp);
                }
                else if (User.IsInRole("student") && userdata.Indeks is not null)
                {
                    await _studentService.DodajKomentarzWersjiJakoStudent(id, userdata.Indeks, KomentarzTemp);
                }
            }
            return RedirectToPage(new { praca?.Id });
        }
    }
}

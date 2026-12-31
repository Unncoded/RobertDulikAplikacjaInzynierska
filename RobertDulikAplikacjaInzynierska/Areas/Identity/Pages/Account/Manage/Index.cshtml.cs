// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.


using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
using RobertDulikAplikacjaInzynierska.Services.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace RobertDulikAplikacjaInzynierska.Areas.Identity.Pages.Account.Manage;

public class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IStudentService _studentService;

    public IndexModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IStudentService studentService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _studentService = studentService;
    }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    [TempData]
    public string? StatusMessage { get; set; }

    public string? name { get; set; }
    public string surname { get; set; }
    public string githublink {  get; set; }
    public Student? student { get; set; }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    [BindProperty]
    public InputModel Input { get; set; } = default!;

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public class InputModel
    {
        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [Display(Name = "Imie uzytkownika")]
        public string? Name { get; set; }
        [Display(Name = "Nazwisko uzytkownika")]
        public string? Surname { get; set; }
        public string? GithubLink { get; set; }
    }

    private async Task LoadAsync(ApplicationUser user)
    {
        var userName = await _userManager.GetUserNameAsync(user);
        var userdata = await _userManager.GetUserAsync(User);
        if (User.IsInRole("student") && userdata?.Indeks != null)
        { 
            student = await _studentService.PobierzStudenta(userdata?.Indeks); //chemy wszystkie prace
        }
        Username = userName;
        if (User.IsInRole("student"))
        {
            Input = new InputModel
            {
                Name = userdata?.Name,
                Surname = userdata?.Surname
            };
        }
        else
        {
            Input = new InputModel
            {
                Name = userdata?.Name,
                Surname = userdata?.Surname
            };
        }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }
        if (User.IsInRole("student"))
        {
            student = await _studentService.PobierzStudenta(user?.Indeks);
        } 
        await LoadAsync(user);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        if (!ModelState.IsValid)
        {
            await LoadAsync(user);
            return Page();
        }

        var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
        if (Input.Name != name && Input.Name != null)
        {
            user.Name = name;
        }
        if (Input.Surname != name && Input.Surname != null)
        {
            user.Surname = surname;
        }
        await _signInManager.RefreshSignInAsync(user);
        StatusMessage = "Dane powinny być już zaktualizowane";
        return RedirectToPage();
    }
}

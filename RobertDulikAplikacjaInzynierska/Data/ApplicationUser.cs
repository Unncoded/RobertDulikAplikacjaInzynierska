using Microsoft.AspNetCore.Identity;
using RobertDulikAplikacjaInzynierska.Data.Models;
namespace RobertDulikAplikacjaInzynierska.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public string? Surname { get; set; } = string.Empty;
    public string? Indeks { get; set; } = string.Empty;
    public string? Mail { get; set; } = string.Empty;
    public string? IdProm { get; set; }
}

using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DAL.Entities;

public class ApplicationUser : IdentityUser<int>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

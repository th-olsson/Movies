using Microsoft.AspNetCore.Identity;

namespace Movies.Core.Entities
{
    // Identity user with our own extra fields. Email, password hash etc. come from IdentityUser.
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
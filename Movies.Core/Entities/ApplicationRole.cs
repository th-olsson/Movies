using Microsoft.AspNetCore.Identity;

namespace Movies.Core.Entities
{
    // Own role class so we can add fields later without changing the DbContext
    public class ApplicationRole : IdentityRole
    {
        public ApplicationRole()
        {
        }

        public ApplicationRole(string roleName) : base(roleName)
        {
        }
    }
}
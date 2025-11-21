using Microsoft.AspNetCore.Identity;

namespace Application_claims.Models
{
    public class Users: IdentityUser
    {
        public string FullName { get; set; }
    }
}
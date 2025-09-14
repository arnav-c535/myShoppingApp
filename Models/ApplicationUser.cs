using Microsoft.AspNetCore.Identity;

namespace myShoppingApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}

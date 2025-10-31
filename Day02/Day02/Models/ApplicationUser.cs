using Microsoft.AspNetCore.Identity;

namespace Day02.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string? Address { get; set; }
    }
}

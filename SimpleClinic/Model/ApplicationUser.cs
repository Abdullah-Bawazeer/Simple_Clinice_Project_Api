using Microsoft.AspNetCore.Identity;

namespace SimpleClinic.Model
{
    public class ApplicationUser :IdentityUser
    {
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
    }
}

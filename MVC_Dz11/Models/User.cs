using Microsoft.AspNetCore.Identity;

namespace MVC_Dz11.Models
{
    public class User : IdentityUser
    {
        
        public string? Name { get; set; }
    }
}

using Microsoft.AspNetCore.Identity;

namespace Catalog.Data.Models
{
    /// <summary>
    /// Represents an application user entity that extends the ASP.NET
    /// IdentityUser with additional domain-specific properties such as
    /// first name, last name, and account creation date. This class is
    /// used for authentication, authorization, and user management
    /// within the catalog system.
    /// </summary>
    public class Userr : IdentityUser
    {
        
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

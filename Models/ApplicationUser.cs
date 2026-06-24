using Microsoft.AspNetCore.Identity;

namespace EmployeeManagement.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public int? EmployeeId { get; set; }
        public virtual Employee? Employee { get; set; }
    }
}

using System;

namespace UserAPI.Models
{
    [Index(nameof(EMail), IsUnique = true)]
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string EMail { get; set; }
        public string? EmployeeID { get; set; }
        public bool IsEmployee { get; set; }
        public bool IsActive { get; set; }
        public string PasswordHash { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    }
}

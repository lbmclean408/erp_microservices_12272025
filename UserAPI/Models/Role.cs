namespace UserAPI.Models
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public virtual ICollection<RoleAccess> RoleAccesss { get; set; } = new List<RoleAccess>();


    }
}

namespace UserAPI.Models
{
    public class Access
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<RoleAccess> RoleAccesss { get; set; } = new List<RoleAccess>();
    }
}

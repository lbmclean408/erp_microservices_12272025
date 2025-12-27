namespace UserAPI.Models
{
    public class RoleAccess
    {
        public Guid Id { get; set; }
        public Guid AccessId { get; set; }
        public Guid RoleId { get; set; }
        public virtual Access Access { get; set; }
        public virtual Role Role { get; set; }       
    }
}

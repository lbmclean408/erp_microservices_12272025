namespace AppStructureAPI.Models
{
    public class AppMenuItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsMenu { get; set; }
        public bool IsActive { get; set; }
        public Guid? ParentID { get; set; }
        public Guid? AppMenuID { get; set; }
        public virtual ICollection<AppMenuItem> Children { get; set; } = new List<AppMenuItem>();
    }
}

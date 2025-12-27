namespace AppStructureAPI.Models
{
    public class AppModule
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public Guid AppMenuID { get; set; }
        public virtual AppMenu AppMenu{ get; set; }
    }
}

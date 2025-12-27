namespace ProductAPI.Models
{
    public class ProductLine
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public Guid CustomerId { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}

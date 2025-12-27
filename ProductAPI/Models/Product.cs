namespace ProductAPI.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ModelNumber { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public Guid ProductLineId { get; set; }
        public virtual ProductLine ProductLine { get; set; }

    }
}

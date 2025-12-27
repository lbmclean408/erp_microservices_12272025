namespace CartAPI.Models
{
    public class CartLine
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public Guid ProductId { get; set; }
        public Guid CartId { get; set; }
        public virtual Cart Cart { get; set; }
    }
}

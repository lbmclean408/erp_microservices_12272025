namespace CartAPI.Models
{
    public class Cart
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; }
        public DateTime CreateDate { get; set; }
        public decimal TotalPrice => CartLines.Sum(l  => l.Price * l.Quantity);
        public bool Cancelled { get; set; }
        public Guid UserId { get; set; }
        public string Notes { get; set; }
        public Guid CustomerId { get; set; }
        public virtual ICollection<CartLine> CartLines { get; set; } = new List<CartLine>();
    }
}

namespace Discount.Models
{
    public class Coupon
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public bool Active { get; set; }
        public Guid ProductId { get; set; }
    }
}

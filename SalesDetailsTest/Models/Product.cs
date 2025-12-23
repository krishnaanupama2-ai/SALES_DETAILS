namespace SalesDetailsTest.Models
{
    public class Product
    {
        public string ProductId {  get; set; }
        public string ProductNmae { get; set; } = string.Empty;
        public decimal UnitPrice {  get; set; }
        public int categoryId {  get; set; }
        public Category Category { get; set; } = default;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}

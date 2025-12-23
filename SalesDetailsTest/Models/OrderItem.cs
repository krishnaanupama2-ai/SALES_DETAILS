namespace SalesDetailsTest.Models
{
    public class OrderItem
    {
        public int OrderItemId {  get; set; }
        public string OrderId {  get; set; }
        public string ProductId {  get; set; }
        public int Quantity {  get; set; }
        public decimal Discount { get; set; }
        public Order Order {  get; set; } 
        public Product Product { get; set; }
    }
}

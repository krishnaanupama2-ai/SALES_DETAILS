namespace SalesDetailsTest.Models
{
    public class Order
    {
        public string OrderId {  get; set; }
        public DateTime OrderDate {  get; set; }
        public decimal ShippingCost {  get; set; }

        public string PaymentMthod {  get; set; }
        public string customerId { get; set; }
        public Customer  Customer {  get; set; }
        public int RegionId { get; set; }
        public Region Regions {  get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}

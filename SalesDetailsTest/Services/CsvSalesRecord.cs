
namespace SalesDetailsTest.Services
{
    public class CsvSalesRecord
    {
        public string OrderId { get; set; }
        public string ProductId { get; set; }
        public string customerId { get; set; }
        public string ProductNmae { get; set; }
        public string Category { get; set; }
        public string Regions { get; set; }
        public DateTime DateOfSale { get; set; }
        public int QuantitySold { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal ShippingCost { get; set; }
        public string PaymentMethod { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress {  get; set; }

    }
}

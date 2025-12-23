using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesDetailsTest.Models
{
    public class Customer 
    {
        [Key]
        public string customerId {  get; set; }
        public string?Name { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public ICollection<Order>Orders { get; set; } = new List<Order>();
    }
}

namespace SalesDetailsTest.Models
{
    public class Category
    {
        public int categoryId { get; set; }
        public string Name { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}

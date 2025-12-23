namespace SalesDetailsTest.Models
{
    public class Region
    {
        public int RegionId {  get; set; }
        public string Name { get; set; }

        public ICollection<Order> Orders { get; set; }   = new List<Order>();


    }
}

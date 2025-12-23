namespace SalesDetailsTest.Models
{
    public class DataRefreshLog
    {
        public int Id { get; set; }
        public string status { get; set; }
        public string message { get; set; }
        public DateTime RunDate { get; set; }
    }
}

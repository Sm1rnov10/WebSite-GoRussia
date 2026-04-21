namespace MyTourSite.Models
{
    public class Hotel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public double Rating { get; set; }
        public decimal PriceFrom { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string ComfortLevel { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty; 
    }
}
namespace MyTourSite.Models
{
    public class Room
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Area { get; set; }   
        public int Capacity { get; set; } 
        public decimal PricePerNight { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Features { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public virtual Hotel? Hotel { get; set; }
    }
}
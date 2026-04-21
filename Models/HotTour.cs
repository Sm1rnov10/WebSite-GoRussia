using System;

namespace MyTourSite.Models
{
    public class HotTour
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; }      
        public decimal Price { get; set; }  
        public decimal OldPrice { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime DepartureDate { get; set; }
        public int RemainingSeats { get; set; }
        public string MetaType { get; set; } = string.Empty;
        public bool KidsAllowed { get; set; }
        public int DiscountPercent { get; set; }
    }
}
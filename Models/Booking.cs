using System;

namespace MyTourSite.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string EntityType { get; set; } = string.Empty; 
        public int EntityId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? CheckInDate { get; set; }  
        public DateTime? CheckOutDate { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int Nights { get; set; }         
        public decimal TotalPrice { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "New";
    }
}
using System.ComponentModel.DataAnnotations;

namespace MyTourSite.Models
{
    public class Excursion
    {
        public int Id { get; set; }
        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        public int DurationHours { get; set; }         
        [StringLength(50)]
        public string Type { get; set; } = string.Empty; 
        [StringLength(50)]
        public string Languages { get; set; } = string.Empty;
        public int MaxGroupSize { get; set; }
        public decimal Price { get; set; }
        [StringLength(200)]
        public string ImageUrl { get; set; } = string.Empty;
        [StringLength(100)]
        public string Tags { get; set; } = string.Empty; 
        public bool KidsAllowed { get; set; }
        public double Rating { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyTourSite.Models
{
    public class Tour
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public int Duration { get; set; } 
        public bool KidsAllowed { get; set; } = false;

        [Required]
        [StringLength(50)]
        public string Accommodation { get; set; } = string.Empty; 

        [Required]
        [StringLength(50)]
        public string Comfort { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Difficulty { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string GroupSize { get; set; } = string.Empty;

        [Required]
        public int Popularity { get; set; }

        [Required]
        public DateTime Date { get; set; } 

        [StringLength(200)]
        public string ImageUrl { get; set; } = string.Empty; 

        [StringLength(100)]
        public string MetaType { get; set; } = string.Empty; 
    }
}
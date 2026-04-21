namespace MyTourSite.Models
{
    public class FilterViewModel
    {
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Duration { get; set; }          
        public bool? KidsAllowed { get; set; }
        public string? Accommodation { get; set; }
        public string? Comfort { get; set; }
        public string? Difficulty { get; set; }
        public string? GroupSize { get; set; }
        public string? SearchText { get; set; }
        public string? SortBy { get; set; }        
    }
}
namespace CinemaBookingApi.DTOs.Movie
{
    public class MovieFilterParams
    {
        public string? Search { get; set; }
        public string? Genre { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
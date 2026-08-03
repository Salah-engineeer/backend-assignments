namespace CinemaBookingApi.DTOs.Booking
{
    public class BookingFilterParams
    {
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int? ShowTimeId { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}

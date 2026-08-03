using CinemaBookingApi.Enums;

namespace CinemaBookingApi.DTOs.Booking
{
    public class BookingDto
    {
        public int Id { get; set; }
        public BookingStatus Status {  get; set; }
        public DateTime BookingDate { get; set; }
        public int CustomerId {  get; set; }
        public string MovieName {  get; set; }
        public DateTime ShowStartTime {  get; set; }
    }
}

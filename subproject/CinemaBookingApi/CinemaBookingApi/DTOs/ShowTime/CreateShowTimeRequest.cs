namespace CinemaBookingApi.DTOs.ShowTime
{
    public class CreateShowTimeRequest
    {
       
        public DateTime ShowTime { get; set; }
        public int AuditoriumId { get; set; }
        public int MovieId { get; set; }
    }
}

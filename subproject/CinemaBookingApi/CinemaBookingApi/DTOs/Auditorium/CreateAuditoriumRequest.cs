namespace CinemaBookingApi.DTOs.Auditorium
{
    public class CreateAuditoriumRequest
    {
        public int RoomNumber { get; set; }
        public int Capacity { get; set; }
        public bool Available { get; set; }
    }
}
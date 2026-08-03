namespace CinemaBookingApi.DTOs.Auditorium
{
    public class UpdateAuditoriumRequest
    {
        public int RoomNumber { get; set; }
        public int Capacity { get; set; }
        public bool Available { get; set; }
    }
}
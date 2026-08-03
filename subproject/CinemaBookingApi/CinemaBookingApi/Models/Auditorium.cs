namespace CinemaBookingApi.Models
{
    public class Auditorium
    {
        public int Id { get; set; }
        public int RoomNumber { get; set; }
        public int Capacity {  get; set; }
        public bool Available { get; set; }

    }
}

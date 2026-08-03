namespace CinemaBookingApi.DTOs.ShowTime
{
    public class ShowTimeDto
    {
        public int Id { get; set; }
        public DateTime ShowTime { get; set; }
        public string MovieName { get; set; }
        public int RoomNumber {  get; set; }

    }
}

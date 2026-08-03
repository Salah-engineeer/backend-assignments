namespace CinemaBookingApi.Exceptions
{
    public class MovieAlreadyExistsException : Exception
    {
        public MovieAlreadyExistsException(string name) : base($"A movie with the title '{name}' already exists.")
        {
        }
    }
}
namespace CinemaBookingApi.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendBookingConfirmationAsync(string toEmail, string customerName, string movieName, DateTime showTime);
        Task SendBookingCancellationAsync(string toEmail, string customerName, string movieName, DateTime showTime);
    }
}
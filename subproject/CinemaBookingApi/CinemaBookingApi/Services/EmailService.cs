using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public Task SendBookingConfirmationAsync(string toEmail, string customerName, string movieName, DateTime showTime)
        {
            _logger.LogInformation(
                "EMAIL SENT to {Email}: Hi {Name}, your booking for '{Movie}' at {ShowTime} is confirmed.",
                toEmail, customerName, movieName, showTime);

            return Task.CompletedTask;
        }

        public Task SendBookingCancellationAsync(string toEmail, string customerName, string movieName, DateTime showTime)
        {
            _logger.LogInformation(
                "EMAIL SENT to {Email}: Hi {Name}, your booking for '{Movie}' at {ShowTime} has been cancelled.",
                toEmail, customerName, movieName, showTime);

            return Task.CompletedTask;
        }
    }
}
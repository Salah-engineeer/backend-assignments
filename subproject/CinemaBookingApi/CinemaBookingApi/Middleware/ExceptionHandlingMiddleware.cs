using System.Net;
using System.Text.Json;
using CinemaBookingApi.Exceptions;

namespace CinemaBookingApi.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var (statusCode, title) = MapException(ex);

                var problemDetails = new
                {
                    status = statusCode,
                    title = title,
                    detail = ex.Message
                };

                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode = statusCode;

                var json = JsonSerializer.Serialize(problemDetails);
                await context.Response.WriteAsync(json);
            }
        }

        private static (int statusCode, string title) MapException(Exception ex)
        {
            return ex switch
            {
                MovieNotFoundException => ((int)HttpStatusCode.NotFound, "Not Found"),
                BookingNotFoundException => ((int)HttpStatusCode.NotFound, "Not Found"),
                CustomerNotFoundException => ((int)HttpStatusCode.NotFound, "Not Found"),
                ShowTimeNotFoundException => ((int)HttpStatusCode.NotFound, "Not Found"),
                AuditoriumNotFoundException => ((int)HttpStatusCode.NotFound, "Not Found"),
                MovieAlreadyExistsException => ((int)HttpStatusCode.Conflict, "Conflict"),
                InvalidBookingException => ((int)HttpStatusCode.UnprocessableEntity, "Unprocessable Entity"),
                _ => ((int)HttpStatusCode.InternalServerError, "Internal Server Error")
            };
        }
    }
}
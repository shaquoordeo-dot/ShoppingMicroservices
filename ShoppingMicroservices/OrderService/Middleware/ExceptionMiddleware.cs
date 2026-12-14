
using System.Net;
using System.Text.Json;

namespace OrderService.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred.");

                context.Response.StatusCode = ex switch
                {
                    OrderService.Exceptions.ProductNotFoundException =>
                        (int)HttpStatusCode.NotFound,

                    HttpRequestException =>
                        (int)HttpStatusCode.BadGateway,

                    ArgumentException =>
                        (int)HttpStatusCode.BadRequest,

                    _ => (int)HttpStatusCode.InternalServerError
                };

                context.Response.ContentType = "application/json";

                var message = ex switch
                {
                    OrderService.Exceptions.ProductNotFoundException =>
                        ex.Message,

                    HttpRequestException =>
                        "Unable to communicate with ProductService.",

                    ArgumentException =>
                        ex.Message,

                    _ => "An internal server error occurred."
                };

                var response = new
                {
                    statusCode = context.Response.StatusCode,
                    message = message
                };

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response));
            }
        }
    }
}

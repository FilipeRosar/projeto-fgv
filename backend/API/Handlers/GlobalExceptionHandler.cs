using FgvVendas.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace FgvVendas.Api.Handlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (status, title) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                ConflitException => (StatusCodes.Status409Conflict, "Conflict occurred"),
                DomainException => (StatusCodes.Status400BadRequest, "Invalid request"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
            };
            if (status == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "An unexpected error occurred.");
            }
            else
            {
                _logger.LogWarning(exception, "A handled exception occurred.");
            }
            await Results.Problem(
                statusCode: status,
                title: title,
                detail: status == StatusCodes.Status500InternalServerError ? "Please contact support." : exception.Message)
                .ExecuteAsync(httpContext);
            return true;
        }
    }
}

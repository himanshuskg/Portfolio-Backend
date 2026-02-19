using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Portfolio.Api.Handlers
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            ProblemDetails problemDetails;

            if (exception is AccountLockedException)
            {
                logger.LogWarning("Account locked event. IP: {IP}, Path: {Path}, Message: {Message}", httpContext.Connection.RemoteIpAddress?.ToString(),
                                                                                                      httpContext.Request.Path, exception.Message);
                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Access Denied",
                    Detail = "Your account is temporarily unavailable.",
                    Instance = httpContext.Request.Path
                };
            }
            else
            {
                logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);

                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Server Error",
                    Detail = "An unexpected error occurred. Please try again later.",
                    Instance = httpContext.Request.Path
                };
            }

            httpContext.Response.StatusCode = problemDetails.Status!.Value;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
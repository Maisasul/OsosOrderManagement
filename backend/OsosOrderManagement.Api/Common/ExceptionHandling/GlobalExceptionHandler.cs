using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace OsosOrderManagement.Api.Common.ExceptionHandling
{
    //If an exception happens anywhere in my API, give me a chance to handle it here.
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            //We only want to handle FluentValidation errors here
            if (exception is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .Select(error => error.ErrorMessage)
                    .ToList();

                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

                await httpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        message = "Validation failed",
                        errors
                    },
                    cancellationToken
                );
                return true;
            }

            if(exception is UnauthorizedAccessException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;

                await httpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        message = "Invalid email or password"
                    }, 
                    cancellationToken
                );
                return true;
            }

            if(exception is InvalidOperationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        message = exception.Message
                    },
                    cancellationToken
                );
                return true;
            }
            return false;
        }

    }
}

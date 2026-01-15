using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Niseko.Domain.Exceptions;

namespace Niseko.Api.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Ocurrió una excepción: {Message}", exception.Message);

            var problemDetails = new ProblemDetails
            {
                Instance = httpContext.Request.Path
            };

            if (exception is DomainException domainEx)
            {
                // Regla de Negocio violada -> 400 Bad Request
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Error de Negocio";
                problemDetails.Detail = domainEx.Message;
            }
            else if (exception is ValidationException validationEx)
            {
                // Error de FluentValidation -> 400 Bad Request con detalles
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Error de Validación";
                problemDetails.Detail = "Uno o más errores de validación ocurrieron.";
                problemDetails.Extensions["errors"] = validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
            }
            else
            {
                // Error inesperado -> 500 Internal Server Error
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                problemDetails.Title = "Error Interno";
                problemDetails.Detail = "Ocurrió un error inesperado en el servidor.";
            }

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
        }
    }
}

using FluentValidation;

namespace RedArbor.API.Middleware;

public class ValidationExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ValidationExceptionMiddleware> _logger;

    public ValidationExceptionMiddleware(
        RequestDelegate next,
        ILogger<ValidationExceptionMiddleware> logger)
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
        catch (ValidationException ex)
        {
            // Errores de FluentValidation → 400 Bad Request
            _logger.LogWarning("Validation error: {Message}", ex.Message);

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            var errors = ex.Errors.Select(e => new
            {
                campo   = e.PropertyName,
                mensaje = e.ErrorMessage
            });

            await context.Response.WriteAsJsonAsync(new
            {
                status = 400,
                titulo = "Error de validación",
                errores = errors
            });
        }
        catch (ArgumentException ex)
        {
            // Errores de dominio (guardas de la entidad) → 400 Bad Request
            _logger.LogWarning("Domain error: {Message}", ex.Message);

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                status  = 400,
                titulo  = "Datos inválidos",
                mensaje = ex.Message
            });
        }
        catch (Exception ex)
        {
            // Cualquier otro error → 500
            _logger.LogError(ex, "Error inesperado");

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                status  = 500,
                titulo  = "Error interno del servidor",
                mensaje = "Ocurrió un error inesperado. Por favor intente nuevamente."
            });
        }
    }
}

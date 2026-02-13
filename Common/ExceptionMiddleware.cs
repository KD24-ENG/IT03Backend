using System.Text.Json;

namespace IT03Backend.Common;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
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
            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/json";

            var response = ApiResponse<string>
                .FailResponse(ex.Message);

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}

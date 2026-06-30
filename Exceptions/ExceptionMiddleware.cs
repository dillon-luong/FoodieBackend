public class ExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (NotFoundException e)
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsJsonAsync(new { error = e.Message });
        }
        catch (UnauthorizedException e)
        {
            context.Response.StatusCode = 403;
            await context.Response.WriteAsJsonAsync(new { error = e.Message });
        }
        catch (ConflictException e)
        {
            context.Response.StatusCode = 409;
            await context.Response.WriteAsJsonAsync(new { error = e.Message });
        }
        catch (ExternalServiceException e)
        {
            context.Response.StatusCode = 502; // Bad Gateway — standard for upstream API failures
            await context.Response.WriteAsJsonAsync(new { error = e.Message });
        }
    }
}
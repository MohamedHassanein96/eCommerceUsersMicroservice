namespace eCommerce.API.Middlewares;

// You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;   
    }

    public async Task Invoke(HttpContext httpContext)
    {


        try
        {
            await _next(httpContext);
        }

        catch(Exception ex)
        {

            if (ex.InnerException is not null)
            {
                _logger.LogError(ex,"Error Type :{ErrorType} - Error Message: {exceptionMessage} ", ex.GetType().ToString(), ex.InnerException.Message);
            }


            httpContext.Response.StatusCode = 500;


            var env = httpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();


            if (env.IsDevelopment())
            {
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    Message = ex.Message,
                    Type = ex.GetType().ToString()
                });
            }
            else
            {
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    Message = "Internal Server Error"
                });
            }

        }

    }
}

// Extension method used to add the middleware to the HTTP request pipeline.
public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}

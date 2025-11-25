using E_Commerce.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Wep.CustomMiddleWears
{
    public class ExceptionHandlerMiddleWear
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExceptionHandlerMiddleWear> logger;

        public ExceptionHandlerMiddleWear(RequestDelegate Next, ILogger<ExceptionHandlerMiddleWear> logger)
        {
            next = Next;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next.Invoke(httpContext);

                await HandlerNotFoundEndPointAsync(httpContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Somthing Went Wrong");
                //Return Custom Error Response
                var Problem = new ProblemDetails()
                {
                    Title = "An UnExpected Error Occured",
                    Detail = ex.Message,
                    Instance = httpContext.Request.Path,
                    Status = ex switch
                    {
                        NotFoundException => StatusCodes.Status404NotFound,
                        _ => StatusCodes.Status500InternalServerError,
                    }
                };
                httpContext.Response.StatusCode = Problem.Status.Value;
                await httpContext.Response.WriteAsJsonAsync(Problem);
            }

        }

        private static async Task HandlerNotFoundEndPointAsync(HttpContext httpContext)
        {
            if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                var Problem = new ProblemDetails()
                {
                    Title = "Error Will Processing The Http Request - EndPoint Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = $"EndPoint => {httpContext.Request.Path} Not Found",
                    Instance = httpContext.Request.Path
                };
                await httpContext.Response.WriteAsJsonAsync(Problem);
            }
        }
    }
}

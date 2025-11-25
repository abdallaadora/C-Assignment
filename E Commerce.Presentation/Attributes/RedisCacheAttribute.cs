using E_Commerce.ServicesAbstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Attributes
{
    internal class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int durationInMin;

        public RedisCacheAttribute(int durationInMin = 5)
        {
            this.durationInMin = durationInMin;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var CacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var CacheKey = CreateCacheKey(context.HttpContext.Request);

            var CacheValue = await CacheService.GetAsync(CacheKey);
            //If Exists
            if (CacheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = CacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            //If Not Exists
            var ExcutedContext = await next.Invoke();

            if (ExcutedContext.Result is OkObjectResult result)
              await  CacheService.SetAsync(CacheKey, result.Value!, TimeSpan.FromMinutes(durationInMin));



        }

        private string CreateCacheKey(HttpRequest request)
        {
            StringBuilder Key = new StringBuilder();
            Key.Append(request.Path);
            foreach (var item in request.Query)
                Key.Append($"|{item.Key}-{item.Value}");
            return Key.ToString();

        }
    }
}

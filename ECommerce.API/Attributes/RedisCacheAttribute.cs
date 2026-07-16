using ECommerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace ECommerce.API.Attributes
{
    public class RedisCacheAttribute: ActionFilterAttribute
    {
        private readonly int _duration;

        public RedisCacheAttribute(int duration)
        {
            _duration = duration;
        }
        //Work Before EndPoint and EndPoint Run
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //GET CacheService from DI Container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            //If data exists in cache, get data from caching + skip Endpoint
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            var data =await cacheService.GetDataAsync(cacheKey);
            if (!string.IsNullOrWhiteSpace(data))
            {
                 context.Result = new ContentResult()
                    {
                        Content = data,
                        ContentType = "application/json",
                        StatusCode = StatusCodes.Status200OK
                    };
                return;
            }

            var executedContext = await next.Invoke();
            if (executedContext.Result is OkObjectResult {Value: not null} ok)
            {
                await cacheService.SetDataAsync(cacheKey, ok.Value.ToString(), TimeSpan.FromSeconds(90));
            }

        }
        private static string CreateCacheKey(HttpRequest request)
        {
            var Key = new StringBuilder();
            Key.Append(request.Path);
            if (request.Query.Any())
            {
                Key.Append('?');
                foreach(var (k,v) in request.Query.OrderBy(X => X.Key))
                {
                    Key.Append(k).Append('=').Append(v).Append('&');
                }
            }
            return Key.ToString();
        }
    }
}

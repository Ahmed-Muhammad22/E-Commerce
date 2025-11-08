using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Services.Abstraction.Contracts;
using System.Text;

namespace Presentation.Attributes
{
    public class RedisCacheAttribute(int durationInSeconds=120) : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<IServiceManager>().CacheService;
            //Data cached or not ==> key
            //key ==> path url + query 
            //api/Products?sort=NameDesc&brandId=1&typeId=2&pageIndex=1&pageSize=10
            //Context.HttpContext.Request.Path => /api/Products
            //Context.HttpContext.Request.Query => key , value => sort ==> NameDesc, brandId ==> 1 , pageIndex ==> 1, pageSize ==> 10
            string key = GenerateKey(context.HttpContext.Request);
            var result = await cacheService.GetCachedValueAsync(key);
            if (result != null)
            {
                context.Result = new ContentResult
                {
                    Content = result,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            var resultContext = await next.Invoke();
            //Cache the data
            if (resultContext.Result is OkObjectResult okObjectResult)
            {
                await cacheService.SetCacheValueAsync(key, okObjectResult.Value, TimeSpan.FromSeconds(durationInSeconds));
            }
        }

        private string GenerateKey(HttpRequest request)
        {
            //string variable ==> add path /api/Products
            //variable ==> add query string values
            var key = new StringBuilder();
            key.Append(request.Path);// /api/Products
            // /api/Products?sort=NameDesc&pageSize=10&pageIndex=1
            // /api/Products?pageSize=10&pageIndex=1&sort=NameDesc
            // /api/Products?pageSize=10&sort=NameDesc&pageIndex=1
            foreach (var item in request.Query)
            {
                // /api/Products?pageSize=10&sort=NameDesc&pageIndex=1
                key.Append($"|{item.Key}-{item.Value}");
            }
            return key.ToString();
        }
    }
}

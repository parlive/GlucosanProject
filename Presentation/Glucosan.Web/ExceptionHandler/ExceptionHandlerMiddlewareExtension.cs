using Microsoft.AspNetCore.Builder;

namespace Glucosan.Web.ExceptionHandler
{
    public static class ExceptionHandlerMiddlewareExtension
    {
        public static void UseAdvancedExceptionHandler(this IApplicationBuilder app)
        {
            app.UseMiddleware<AdvancedExceptionHandler>();
        }
    }
}

using BookLendingAPI.Middleware;

namespace BookLendingAPI.Extension
{
    public static class ExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}

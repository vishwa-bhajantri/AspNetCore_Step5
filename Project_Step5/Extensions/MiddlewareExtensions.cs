using Project_Step5.Middleware;

namespace Project_Step5.Extensions
{
    public static class MiddlewareExtensions
    {
        //Extension Methods to Maintain the Middlewares

        public static IApplicationBuilder UseCustomMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<LoggingMiddleware>();
            app.UseMiddleware<AuthenticationMiddleware>();
            app.UseMiddleware<AuthorizationMiddleware>();

            return app;
        }
    }
}

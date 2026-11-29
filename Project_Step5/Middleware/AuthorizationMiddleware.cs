namespace Project_Step5.Middleware
{
    public class AuthorizationMiddleware
    {
        public readonly RequestDelegate _next;
        public AuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? userName = context.Request.Headers["UserName"];
            string? UserApiKey = context.Request.Headers["UserApiKey"];

            if (userName == "Vishwa" && UserApiKey == "6789")
            {

                await _next(context);
            }

            else
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized User");
                return;
            }
        }
    }
}

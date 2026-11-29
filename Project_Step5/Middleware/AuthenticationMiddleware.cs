namespace Project_Step5.Middleware
{
    public class AuthenticationMiddleware
    {
        public readonly RequestDelegate _next;
        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? userName = context.Request.Headers["UserName"];

            if (userName != "Vishwa")
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized User");
                return;
            }

            else
            {
                //context.Response.StatusCode = 200;
                //return context.Response.WriteAsync("Authorized user");

                await _next(context);
            }
        }
    }
}

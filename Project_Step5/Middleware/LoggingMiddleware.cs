namespace Project_Step5.Middleware
{
    public class LoggingMiddleware
    {

        public readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? userName = context.Request.Headers["UserName"];

            Console.WriteLine(userName);

            await _next(context);
        }

    }
}

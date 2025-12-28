namespace UserApi.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var start = DateTime.UtcNow;

            Console.WriteLine($"[Request] {context.Request.Method} {context.Request.Path}");

            await _next(context);

            var durationMs = (DateTime.UtcNow - start).TotalMilliseconds;
            Console.WriteLine($"[Response] {context.Response.StatusCode} in {durationMs:0}ms");
        }
    }
}

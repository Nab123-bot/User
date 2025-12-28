using UserApi.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();
app.MapGet("/", () => "API is running. Try GET /users");
app.MapControllers();

app.Run();

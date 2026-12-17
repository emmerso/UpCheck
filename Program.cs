var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/", () => "UpCheck");
app.Run("http://0.0.0.0:5000");

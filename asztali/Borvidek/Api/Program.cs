using Borvidekek.Api;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5000");

builder.Services.AddControllers();
builder.Services.AddSingleton(new RegionRepository(
    Path.Combine(AppContext.BaseDirectory, "borvidek.csv")));

var app = builder.Build();
app.MapControllers();
app.Run();

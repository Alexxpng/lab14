using Laboratorio14A;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var connectionString = builder.Configuration.GetConnectionString("Lab")
    ?? "Data Source=laboratorio14a.db;Foreign Keys=True";
builder.Services.AddDbContext<LabContext>(options => options.UseSqlite(connectionString));
var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LabContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/", () => "Laboratorio 14A — API de productos, clientes y facturas");
app.MapControllers();

app.Run();

using Laboratorio14A;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
var connectionString = builder.Configuration.GetConnectionString("Lab")
    ?? "Data Source=laboratorio14a.db;Foreign Keys=True";
builder.Services.AddDbContext<LabContext>(options => options.UseSqlite(connectionString));
var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LabContext>();
    await db.Database.MigrateAsync();
}

app.MapGet("/", () => "Laboratorio 14A — API de productos, clientes y facturas");
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Laboratorio 14A v1"));
}
app.MapControllers();

app.Run();

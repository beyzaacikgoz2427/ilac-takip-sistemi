using System.Data;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// PostgreSQL Baglantisi
var baglantiCumlesi = builder.Configuration.GetConnectionString("PostgreSqlBaglantisi");
builder.Services.AddScoped<IDbConnection>(sp => new NpgsqlConnection(baglantiCumlesi));

// Web ve Mobil (Flutter) erisimi icin CORS ayari
builder.Services.AddCors(options =>
{
    options.AddPolicy("TumPlatformlarIzin", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "IlacTakip API v1");
    });
}
 
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("TumPlatformlarIzin");
app.UseAuthorization();
app.MapControllers();

app.Run();

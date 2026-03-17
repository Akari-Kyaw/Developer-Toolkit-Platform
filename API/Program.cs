using Microsoft.EntityFrameworkCore;
using API.Models;
using API.Repositories;
using API.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174") // your Vue frontend
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// In-memory database (optional, for testing)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("JsonDb"));
builder.Services.AddScoped<IStringifyRecordRepository, StringifyRecordRepository>();
builder.Services.AddScoped<StringifyService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
var app = builder.Build();

// Enable Swagger in development only (optional, but recommended)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "JSON Formatter API V1");
        c.RoutePrefix = string.Empty; // opens Swagger at root URL: http://localhost:5000/
    });
}

// Middleware
app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Allow GhohaTube React application to access the API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowGhohaTube", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register SQL Server connection for Dapper.
builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(
        builder.Configuration.GetConnectionString(
            "MoviesAdminContext")));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Enable CORS for the React frontend.
app.UseCors("AllowGhohaTube");

app.UseAuthorization();

app.MapControllers();

app.Run();
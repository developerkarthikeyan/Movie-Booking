using movie_booking.Services;
using movie_booking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using movie_booking.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddDbContext<AppDbContex>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
builder.Services.AddScoped<IMovieInterface, MovieServce>();
builder.Services.AddScoped<ISeatBookService, SeatBookService>();
builder.Services.AddScoped<ISeatService, SeatServeService>();
builder.Services.AddScoped<IuserService, UserServices>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<IAuthService, AuthService>();


var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

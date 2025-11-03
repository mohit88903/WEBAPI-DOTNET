using DataAcessLayer.ApplicationContext;
using Microsoft.EntityFrameworkCore;
using BusinessLayer.Interface;
using BusinessLayer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// ? Add DbContext and read connection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));





builder.Services.AddScoped<IShirts, Shirts>();
builder.Services.AddScoped<IWatchs, Watchs>();
builder.Services.AddScoped<ITshirts, Tshirts>();




builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

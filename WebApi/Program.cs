using Enitity.Models;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddDbContext<_330899386Context>(options => options.UseSqlServer(builder.Configuration.GetConnectionString
    ("Data Source=SRV2\\PUPILS;Initial Catalog=330899386;Integrated Security=True;Trust Server Certificate=True")), ServiceLifetime.Transient);

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();

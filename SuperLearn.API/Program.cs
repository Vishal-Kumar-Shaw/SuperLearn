using SuperLearn.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

// Create builder -  builder in .NET is used to configure and create a web application host.
var builder = WebApplication.CreateBuilder(args);

// Configure DbContext with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add services to the container.
builder.Services.AddControllers();
var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapControllers();

app.Run();
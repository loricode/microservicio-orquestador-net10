using Application.Interfaces.EquipmentRepository;
using Application.Services;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Repository.Equipment;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// Repository
builder.Services.AddScoped<IEquipmentRepository, EquipmentRepository>();

//Services
builder.Services.AddScoped<EquipmentService>();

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


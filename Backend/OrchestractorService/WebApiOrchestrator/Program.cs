using WebApiOrchestrator.Interfaces;
using WebApiOrchestrator.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient<IEmployeeServiceExternal, EmployeeServiceExternal>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5103");
});

builder.Services.AddHttpClient<IEquipmentServiceExternal, EquipmentServiceExternal>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5228");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

//app.UseAuthorization();

app.MapControllers();

app.Run();

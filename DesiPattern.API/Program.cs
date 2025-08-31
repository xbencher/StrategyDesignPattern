using DesignPatterns.Core.Domains.StrategyModels.VehicleTypes;
using DesignPatterns.Core.Domains.StrategyModels.VehicleTypes.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();              // ✅ Enable controllers
builder.Services.AddEndpointsApiExplorer();     // For Swagger
builder.Services.AddSwaggerGen();

// Add Services
builder.Services.AddScoped<INormalVehicle,  NormalVehicle>();
builder.Services.AddScoped<ISportVehicle, SportsVehicle>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();  // ✅ Maps all your controllers automatically

app.Run();
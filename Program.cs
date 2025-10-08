using Microsoft.EntityFrameworkCore;
using inventarioapi.Data;
var builder = WebApplication.CreateBuilder(args);
// Registrar DbContext
builder.Services.AddDbContext<AppDbContext>(options =>  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI(
    c => {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Inventario API V1");
        c.RoutePrefix = string.Empty; // Swagger en la raíz
    }
);
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
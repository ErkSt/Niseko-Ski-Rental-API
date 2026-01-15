using Microsoft.EntityFrameworkCore;
using Niseko.Api.Middleware;
using Niseko.Application;
using Niseko.Infrastructure;
using Niseko.Infrastructure.Data;
using System;

var builder = WebApplication.CreateBuilder(args);

// 1. Inyectar capas (Application e Infrastructure)
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// 2. Configurar API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Registrar Manejo de Excepciones
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();



var app = builder.Build();

// 4. Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler(); // Usar el handler que definimos arriba
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
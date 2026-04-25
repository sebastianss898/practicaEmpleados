
global using GestionEmployes.Models;
global using GestionEmployes.Data;


using Microsoft.EntityFrameworkCore;
using GestionEmployes.Repositories;
using GestionEmployes.Services;

using Scalar.AspNetCore;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

builder.Services.AddDbContext<GestionEmployesContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<EmpleadosService>();
builder.Services.AddScoped<DepartamentoService>();
builder.Services.AddScoped<ProyectoService>();
builder.Services.AddScoped<AsignacionProyectosService>();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();



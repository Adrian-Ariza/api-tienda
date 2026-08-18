using API_TIENDA.Interfaces;
using API_TIENDA.interfaz;
using API_TIENDA.Models;
using API_TIENDA.services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IGetbyName<Usuario>, UserService>();
builder.Services.AddScoped<ITiendaService<Usuario>, UserService>();
builder.Services.AddScoped<IGetByIds<Venta>, VentaService>();
builder.Services.AddScoped<ITiendaService<Venta>, VentaService>();
builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.AddScoped<IdbContext, TiendaContext>();

builder.Services.AddDbContext<TiendaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection")));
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

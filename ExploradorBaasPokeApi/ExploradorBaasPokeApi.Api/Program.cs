using ExploradorBaasPokeApi.Api.Middlewares;
using ExploradorBaasPokeApi.Aplicacion.Contratos;
using ExploradorBaasPokeApi.Infraestructura.Clientes;
using ExploradorBaasPokeApi.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


string? cadenaMySql = builder.Configuration.GetConnectionString("MySql");
builder.Services.AddDbContext<ExploradorBaasPokeDbContext>(opciones =>
{
    opciones.UseMySql(cadenaMySql, ServerVersion.AutoDetect(cadenaMySql));
});


builder.Services.AddHttpClient<IPokeApiRepositorio, PokeApiRepositorio>(cliente =>
{
    cliente.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
    cliente.Timeout = TimeSpan.FromSeconds(15);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<MiddlewareErrores>();

app.MapControllers();

app.Run();

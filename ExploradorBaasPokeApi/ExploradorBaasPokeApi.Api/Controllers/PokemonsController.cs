using ExploradorBaasPokeApi.Aplicacion.Contratos;
using ExploradorBaasPokeApi.Aplicacion.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ExploradorBaasPokeApi.Api.Controllers;

[ApiController]
[Route("api/pokemons")]
public sealed class PokemonsController : ControllerBase
{
    private readonly IPokeApiRepositorio _pokeApiRepositorio;

    public PokemonsController(IPokeApiRepositorio pokeApiRepositorio)
    {
        _pokeApiRepositorio = pokeApiRepositorio;
    }

    // GET: /api/pokemons?limit=20&offset=0
    [HttpGet]
    public async Task<ActionResult<PaginaPokemonsDto>> ObtenerListado(
        [FromQuery] int limit = 20,
        [FromQuery] int offset = 0,
        CancellationToken cancellationToken = default)
    {
        var resultado = await _pokeApiRepositorio.ObtenerPokemonsAsync(limit, offset, cancellationToken);
        return Ok(resultado);
    }

    // GET: /api/pokemons/buscar?nombre=pikachu
    [HttpGet("buscar")]
    public async Task<ActionResult<PokemonResumenDto>> BuscarPorNombre(
        [FromQuery] string nombre,
        CancellationToken cancellationToken = default)
    {
        var resultado = await _pokeApiRepositorio.BuscarPokemonPorNombreAsync(nombre, cancellationToken);
        return Ok(resultado);
    }
}

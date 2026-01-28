using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ExploradorBaasPokeApi.Aplicacion.Contratos;
using ExploradorBaasPokeApi.Aplicacion.Dtos;
using ExploradorBaasPokeApi.Aplicacion.Errores;
using ExploradorBaasPokeApi.Dominio.Entidades;
using ExploradorBaasPokeApi.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace ExploradorBaasPokeApi.Infraestructura.Clientes;

public sealed class PokeApiRepositorio : IPokeApiRepositorio
{
    private readonly HttpClient _httpClient;
    private readonly ExploradorBaasPokeDbContext _dbContext;

    private static readonly JsonSerializerOptions OpcionesJson = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public PokeApiRepositorio(HttpClient httpClient, ExploradorBaasPokeDbContext dbContext)
    {
        _httpClient = httpClient;
        _dbContext = dbContext;
    }

    public async Task<PaginaPokemonsDto> ObtenerPokemonsAsync(int limit, int offset, CancellationToken cancellationToken)
    {
        int limitSeguro = limit <= 0 ? 20 : Math.Min(limit, 200);
        int offsetSeguro = offset < 0 ? 0 : offset;

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await _httpClient.GetAsync($"pokemon?limit={limitSeguro}&offset={offsetSeguro}", cancellationToken);
        }
        catch (Exception ex)
        {
            throw new ApiExternaException("Error consultando la API externa (PokeAPI).", null, ex);
        }

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new ApiExternaException(
                $"La API externa respondió con error {(int)respuesta.StatusCode}.",
                (int)respuesta.StatusCode
            );
        }

        var data = await respuesta.Content.ReadFromJsonAsync<RespuestaListaPokemonsPokeApi>(OpcionesJson, cancellationToken)
                   ?? new RespuestaListaPokemonsPokeApi();

        var pagina = new PaginaPokemonsDto
        {
            TotalRegistros = data.Count,
            Limit = limitSeguro,
            Offset = offsetSeguro
        };

        
        int posibleSiguiente = offsetSeguro + limitSeguro;
        pagina.SiguienteOffset = posibleSiguiente < data.Count ? posibleSiguiente : null;

        int posibleAnterior = offsetSeguro - limitSeguro;
        pagina.AnteriorOffset = offsetSeguro > 0 ? Math.Max(posibleAnterior, 0) : null;

        foreach (var item in data.Results)
        {
            pagina.Resultados.Add(new PokemonResumenDto
            {
                Id = ExtraerIdDesdeUrl(item.Url),
                Nombre = item.Name
            });
        }

        
        await GuardarPokemonsEnDbAsync(pagina.Resultados, cancellationToken);

        return pagina;
    }

    public async Task<PokemonResumenDto> BuscarPokemonPorNombreAsync(string nombre, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new NoEncontradoException("Debes enviar un nombre válido.");

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await _httpClient.GetAsync($"pokemon/{nombre.Trim().ToLowerInvariant()}", cancellationToken);
        }
        catch (Exception ex)
        {
            throw new ApiExternaException("Error consultando la API externa (PokeAPI).", null, ex);
        }

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            throw new NoEncontradoException("Pokémon no encontrado.");

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new ApiExternaException(
                $"La API externa respondió con error {(int)respuesta.StatusCode}.",
                (int)respuesta.StatusCode
            );
        }

        var p = await respuesta.Content.ReadFromJsonAsync<PokemonDetallePokeApi>(OpcionesJson, cancellationToken);
        if (p is null) throw new ApiExternaException("Respuesta inválida desde la API externa.");

        var resumen = new PokemonResumenDto
        {
            Id = p.Id,
            Nombre = p.Name
        };

        await GuardarPokemonEnDbAsync(resumen, cancellationToken);

        return resumen;
    }

    private static int ExtraerIdDesdeUrl(string url)
    {
        
        if (string.IsNullOrWhiteSpace(url)) return 0;

        var partes = url.TrimEnd('/').Split('/');
        var ultimo = partes.LastOrDefault();
        return int.TryParse(ultimo, out int id) ? id : 0;
    }

    private async Task GuardarPokemonsEnDbAsync(List<PokemonResumenDto> pokemons, CancellationToken cancellationToken)
    {
        foreach (var p in pokemons)
        {
            if (p.Id <= 0) continue;

            var pokemonDb = await _dbContext.Pokemons
                .FirstOrDefaultAsync(x => x.Id == p.Id, cancellationToken);

            if (pokemonDb is null)
            {
                pokemonDb = new Pokemon { Id = p.Id };
                _dbContext.Pokemons.Add(pokemonDb);
            }

            pokemonDb.Nombre = p.Nombre;
            pokemonDb.FechaActualizacionUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task GuardarPokemonEnDbAsync(PokemonResumenDto p, CancellationToken cancellationToken)
    {
        if (p.Id <= 0) return;

        var pokemonDb = await _dbContext.Pokemons
            .FirstOrDefaultAsync(x => x.Id == p.Id, cancellationToken);

        if (pokemonDb is null)
        {
            pokemonDb = new Pokemon { Id = p.Id };
            _dbContext.Pokemons.Add(pokemonDb);
        }

        pokemonDb.Nombre = p.Nombre;
        pokemonDb.FechaActualizacionUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}

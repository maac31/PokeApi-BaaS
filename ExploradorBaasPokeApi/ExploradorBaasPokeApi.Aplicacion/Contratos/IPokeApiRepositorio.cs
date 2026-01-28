using ExploradorBaasPokeApi.Aplicacion.Dtos;

namespace ExploradorBaasPokeApi.Aplicacion.Contratos;

public interface IPokeApiRepositorio
{
    Task<PaginaPokemonsDto> ObtenerPokemonsAsync(int limit, int offset, CancellationToken cancellationToken);
    Task<PokemonResumenDto> BuscarPokemonPorNombreAsync(string nombre, CancellationToken cancellationToken);
}

namespace ExploradorBaasPokeApi.Aplicacion.Dtos;

public sealed class PaginaPokemonsDto
{
    public int TotalRegistros { get; set; }
    public int Limit { get; set; }
    public int Offset { get; set; }

    // Ayuda al frontend (sin tener que parsear "next/previous")
    public int? SiguienteOffset { get; set; }
    public int? AnteriorOffset { get; set; }

    public List<PokemonResumenDto> Resultados { get; set; } = new();
}

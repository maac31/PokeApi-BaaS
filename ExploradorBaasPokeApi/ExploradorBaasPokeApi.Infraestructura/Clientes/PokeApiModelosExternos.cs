using System.Text.Json.Serialization;

namespace ExploradorBaasPokeApi.Infraestructura.Clientes;

public sealed class RespuestaListaPokemonsPokeApi
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("results")]
    public List<ItemPokemonPokeApi> Results { get; set; } = new();
}

public sealed class ItemPokemonPokeApi
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

public sealed class PokemonDetallePokeApi
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

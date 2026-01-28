namespace ExploradorBaasPokeApi.Dominio.Entidades;

public sealed class Pokemon
{
    public int Id { get; set; } // Id viene de PokeAPI

    public string Nombre { get; set; } = string.Empty;

    public DateTime FechaActualizacionUtc { get; set; } = DateTime.UtcNow;
}

using ExploradorBaasPokeApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ExploradorBaasPokeApi.Infraestructura.Persistencia;

public sealed class ExploradorBaasPokeDbContext : DbContext
{
    public ExploradorBaasPokeDbContext(DbContextOptions<ExploradorBaasPokeDbContext> options) : base(options) { }

    public DbSet<Pokemon> Pokemons => Set<Pokemon>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pokemon>(entidad =>
        {
            entidad.ToTable("pokemons");
            entidad.HasKey(x => x.Id);

            // IMPORTANTÍSIMO: el Id lo trae la API externa, NO autoincrement
            entidad.Property(x => x.Id).ValueGeneratedNever();

            entidad.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
            entidad.Property(x => x.FechaActualizacionUtc).IsRequired();
        });
    }
}

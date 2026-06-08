using Microsoft.EntityFrameworkCore;
using AgroSpace.API.Models;
using BCrypt.Net;

namespace AgroSpace.API.Data
{
   
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Produtor> Produtores => Set<Produtor>();
        public DbSet<Fazenda> Fazendas => Set<Fazenda>();
        public DbSet<AlertaClimatico> Alertas => Set<AlertaClimatico>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          
            modelBuilder.Entity<Produtor>(e =>
            {
                e.ToTable("T_AGS_PRODUTOR");
                e.HasKey(p => p.Id);
                e.Property(p => p.Nome).IsRequired().HasMaxLength(150);
                e.Property(p => p.Email).IsRequired().HasMaxLength(150);
                e.HasIndex(p => p.Email).IsUnique();
                e.Property(p => p.SenhaHash).IsRequired();
            });

        
            modelBuilder.Entity<Fazenda>(e =>
            {
                e.ToTable("T_AGS_FAZENDA");
                e.HasKey(f => f.Id);
                e.Property(f => f.Nome).IsRequired().HasMaxLength(150);
                e.Property(f => f.Latitude).IsRequired();
                e.Property(f => f.Longitude).IsRequired();
                
                e.Ignore(f => f.NomeCultura);
            });

           
            modelBuilder.Entity<AlertaClimatico>(e =>
            {
                e.ToTable("T_AGS_ALERTA");
                e.HasKey(a => a.Id);
                e.Property(a => a.Mensagem).IsRequired();
                
                e.Property(a => a.Tipo).HasConversion<string>();
                e.Property(a => a.Severidade).HasConversion<string>();
            });
        }

       
        public static void SeedDados(AppDbContext db, ILogger logger)
        {
        
            db.Database.EnsureCreated();

            if (db.Produtores.Any()) return; 

            logger.LogInformation("Populando banco com dados de exemplo...");

            
            var produtor = new Produtor
            {
                Nome = "Joao Boht",
                Email = "[email protected]",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                DataCadastro = DateTime.UtcNow,
                Ativo = true
            };
            db.Produtores.Add(produtor);
            db.SaveChanges();

            
            db.Fazendas.AddRange(
                new Fazenda(produtor.Id, "Fazenda Boa Esperanca", -12.55, -55.71, 850, 1),
                new Fazenda(produtor.Id, "Sitio Serra Azul", -28.29, -49.93, 120, 3)
            );
            db.SaveChanges();

            logger.LogInformation("Dados de exemplo inseridos com sucesso.");
        }
    }
}

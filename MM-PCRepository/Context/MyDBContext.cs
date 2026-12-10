using AssistenciaDomain;
using AssistenciaRepository.Mapping;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace AssistenciaRepository.Context
{
    public class MyDBContext : DbContext
    {
        private readonly string _connectionString;

        public MyDBContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            _connectionString = string.Empty;
        }

        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
        public DbSet<Peca> Pecas => Set<Peca>();
        public DbSet<OrdemServico> OrdensServico => Set<OrdemServico>();
        public DbSet<OrdemServicoItem> OrdensServicoItens => Set<OrdemServicoItem>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured && !string.IsNullOrWhiteSpace(_connectionString))
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ClienteMap());
            modelBuilder.ApplyConfiguration(new EquipamentoMap());
            modelBuilder.ApplyConfiguration(new PecaMap());
            modelBuilder.ApplyConfiguration(new OrdemServicoMap());
            modelBuilder.ApplyConfiguration(new OrdemServicoItemMap());
        }
    }
}
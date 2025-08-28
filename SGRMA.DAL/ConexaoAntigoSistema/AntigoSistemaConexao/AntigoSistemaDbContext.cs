using Microsoft.EntityFrameworkCore;
using SGRMA.Model.AntigoSistema;

namespace SGRMA.DAL.ConexaoAntigoSistema.AntigoSistemaConexao
{
    public class AntigoSistemaDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        private readonly string _connectionString;

        public AntigoSistemaDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }
        public DbSet<Cadastro> Cadastro { get; set; }
        public DbSet<SitDistR> SitDistR { get; set; }
        public DbSet<SitRec> SitRec { get; set; }
        public DbSet<SitRt> SitRt { get; set; }
        public DbSet<SitClas> SitClas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString, options =>
                {
                    options.CommandTimeout(20000);
                });
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cadastro>()
                .HasKey(e => e.Nim); // define Nim como chave primária

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.SituacaoRec)
                .HasColumnName("Situacao_Rec");

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.DatasituacaoRec)
                .HasColumnName("Datasituacao_Rec");

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.SituacaoClass)
                .HasColumnName("Situacao_Class");

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.DatasituacaoClass)
                .HasColumnName("Datasituacao_Class");

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.SituacaoDist)
                .HasColumnName("Situacao_Dist");

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.DatasituacaoDist)
                .HasColumnName("Datasituacao_Dist");

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.SituacaoRt)
                .HasColumnName("Situacao_RT");

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.DatasituacaoRt)
                .HasColumnName("Datasituacao_RT");

            modelBuilder.Entity<Cadastro>()
                .Property(e => e.Datanascimento)
                .HasColumnName("Datanascimento");


            modelBuilder.Entity<SitRec>()
                .HasKey(e => e.Codigo);

            modelBuilder.Entity<SitClas>()
                .HasKey(e => e.Codigo);

            modelBuilder.Entity<SitDistR>()
                .HasKey(e => e.Codigo);

            modelBuilder.Entity<SitRt>()
                .HasKey(e => e.Codigo);
        }


    }
}

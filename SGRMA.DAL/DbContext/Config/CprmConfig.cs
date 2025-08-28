using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGRMA.Model;

namespace SGRMA.DAL.DbContext.Config
{
    public class CprmConfig: IEntityTypeConfiguration<Cprm>
    {
        public void Configure(EntityTypeBuilder<Cprm> builder)
        {
            builder.ToTable("Cprm");
            builder.Property(x=>x.Codcprm);
            builder.HasKey(x => x.Provchave);
            builder.Property(x => x.Descricao);
            builder.Property(e => e.NrRuaAvenida)
                .HasMaxLength(30)
                .HasColumnName("nr_rua_avenida");


            builder.HasOne(d => d.ProvchaveNavigation)
                .WithOne(p => p.Cprm)
                .HasForeignKey<Cprm>(d => d.Provchave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cprm_prov_fk");
        }
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SGRMA.Model;

#nullable disable

namespace SGRMA.DAL.DbContext
{
    public partial class DbSgrmContext : IdentityDbContext<ApplicationUser>
    {
        public DbSgrmContext()
        {
        }

        public DbSgrmContext(DbContextOptions<DbSgrmContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Acesso> Acessos { get; set; }
        public virtual DbSet<AntigoCombLingua> AntigoCombLinguas { get; set; }
        public virtual DbSet<AntigoCombatente> AntigoCombatentes { get; set; }
        public virtual DbSet<Auxiliar> Auxiliars { get; set; }
        //public virtual DbSet<BackgroundJob> BackgroundJobs { get; set; }
        public virtual DbSet<Centrinst> Centrinsts { get; set; }
        public virtual DbSet<ConfiguracaoMapaSituacao> ConfiguracaoMapaSituacaos { get; set; }
        public virtual DbSet<ConheDesportivo> ConheDesportivos { get; set; }
        public virtual DbSet<ConheTecnico> ConheTecnicos { get; set; }
        public virtual DbSet<Contacto> Contactos { get; set; }
        public virtual DbSet<Contrato> Contratos { get; set; }
        public virtual DbSet<Controlo> Controlos { get; set; }
        public virtual DbSet<ControloUserFormulario> ControloUserFormularios { get; set; }
        public virtual DbSet<Cprm> Cprms { get; set; }
        public virtual DbSet<Cra> Cras { get; set; }
        public virtual DbSet<Curso> Cursos { get; set; }
        public virtual DbSet<Declaracao> Declaracaos { get; set; }
        public virtual DbSet<Desp> Desps { get; set; }
        public virtual DbSet<Desporto> Desportos { get; set; }
        public virtual DbSet<DispositivoInformatico> DispositivoInformaticos { get; set; }
        public virtual DbSet<Dist> Dists { get; set; }
        public virtual DbSet<Doc> Docs { get; set; }
        public virtual DbSet<Documentofirm> Documentofirms { get; set; }
        //public virtual DbSet<DynamicEntityProperty> DynamicEntityProperties { get; set; }
        //public virtual DbSet<DynamicEntityPropertyValue> DynamicEntityPropertyValues { get; set; }
        //public virtual DbSet<DynamicProperty> DynamicProperties { get; set; }
        //public virtual DbSet<DynamicPropertyValue> DynamicPropertyValues { get; set; }
        //public virtual DbSet<Edition> Editions { get; set; }
        public virtual DbSet<Email> Emails { get; set; }
        public virtual DbSet<Empmodulo> Empmodulos { get; set; }
        public virtual DbSet<Entid> Entids { get; set; }
        //public virtual DbSet<EntityChange> EntityChanges { get; set; }
        //public virtual DbSet<EntityChangeSet> EntityChangeSets { get; set; }
        //public virtual DbSet<EntityPropertyChange> EntityPropertyChanges { get; set; }
        public virtual DbSet<Especialidade> Especialidades { get; set; }
        public virtual DbSet<Exclin> Exclins { get; set; }
        public virtual DbSet<ExmeMedicAux> ExmeMedicAuxes { get; set; }
        //public virtual DbSet<Feature> Features { get; set; }
        public virtual DbSet<FerimentoContusao> FerimentoContusaos { get; set; }
        public virtual DbSet<Formac> Formacs { get; set; }
        public virtual DbSet<Imenu> Imenus { get; set; }
        public virtual DbSet<ImenuItem> ImenuItems { get; set; }
        public virtual DbSet<Junta> Junta { get; set; }
        public virtual DbSet<Language> Languages { get; set; }
        //public virtual DbSet<LanguageText> LanguageTexts { get; set; }
        public virtual DbSet<Ling> Lings { get; set; }
        public virtual DbSet<Localid> Localids { get; set; }
        public virtual DbSet<Mancdoc> Mancdocs { get; set; }
        public virtual DbSet<Mancebo> Mancebos { get; set; }
        public virtual DbSet<Mancfam> Mancfams { get; set; }
        public virtual DbSet<Manclingua> Manclinguas { get; set; }
        public virtual DbSet<MensagemSms> MensagemSms { get; set; }
        public virtual DbSet<Menu> Menus { get; set; }
        public virtual DbSet<MenuRol> MenuRols { get; set; }
        public virtual DbSet<MovimentoServicoMilitar> MovimentoServicoMilitars { get; set; }
        public virtual DbSet<Nivel> Nivels { get; set; }
        //public virtual DbSet<Notification> Notifications { get; set; }
        //public virtual DbSet<NotificationSubscription> NotificationSubscriptions { get; set; }
        public virtual DbSet<Ocorrencia> Ocorrencias { get; set; }
        //public virtual DbSet<OrganizationUnit> OrganizationUnits { get; set; }
        //public virtual DbSet<OrganizationUnitRole> OrganizationUnitRoles { get; set; }
        public virtual DbSet<Orgao> Orgaos { get; set; }
        public virtual DbSet<Orient> Orients { get; set; }
        public virtual DbSet<Pad> Pads { get; set; }
        public virtual DbSet<Padm> Padms { get; set; }
        public virtual DbSet<Paise> Paises { get; set; }
        public virtual DbSet<ParticipCombateGuerrilha> ParticipCombateGuerrilhas { get; set; }
        public virtual DbSet<Patent> Patents { get; set; }
        //public virtual DbSet<Permission> Permissions { get; set; }
        public virtual DbSet<Pessoa> Pessoas { get; set; }
        public virtual DbSet<Pic> Pics { get; set; }
        public virtual DbSet<Prov> Provs { get; set; }
        public virtual DbSet<Prova> Provas { get; set; }
        public virtual DbSet<ProvaExamesMedico> ProvaExamesMedicos { get; set; }
        public virtual DbSet<ProvaOrientaco> ProvaOrientacoes { get; set; }
        public virtual DbSet<Psicot> Psicots { get; set; }
        public virtual DbSet<Recen> Recens { get; set; }
        public virtual DbSet<RecenFrequencia> RecenFrequencia { get; set; }
        public virtual DbSet<Recenl> Recenls { get; set; }
        public virtual DbSet<Reciclagem> Reciclagems { get; set; }
        public virtual DbSet<Regime> Regimes { get; set; }
        public virtual DbSet<Reservterrit> Reservterrits { get; set; }
        public virtual DbSet<Rol> Rols { get; set; }
        public virtual DbSet<Relatorio> Relatorios { get; set; }
        //public virtual DbSet<Role> Roles { get; set; }
        //public virtual DbSet<RoleClaim> RoleClaims { get; set; }
        //public virtual DbSet<Setting> Settings { get; set; }
        public virtual DbSet<Sexo> Sexos { get; set; }
        public virtual DbSet<Sit> Sits { get; set; }
        public virtual DbSet<Sitl> Sitls { get; set; }
        public virtual DbSet<Telefone> Telefones { get; set; }
        //public virtual DbSet<Tenant> Tenants { get; set; }
        //public virtual DbSet<TenantNotification> TenantNotifications { get; set; }
        public virtual DbSet<Teste> Testes { get; set; }
        public virtual DbSet<TesteComChave> TesteComChaves { get; set; }
        public virtual DbSet<TesteSemChave> TesteSemChaves { get; set; }
        public virtual DbSet<Testm> Testms { get; set; }
        public virtual DbSet<TipoGraficoSituacao> TipoGraficoSituacaos { get; set; }
        public virtual DbSet<Tipodoc> Tipodocs { get; set; }
        public virtual DbSet<Unidade> Unidades { get; set; }
        public virtual DbSet<UnidadeOrgao> UnidadeOrgaos { get; set; }
        //public virtual DbSet<User> Users { get; set; }
        //public virtual DbSet<UserAccount> UserAccounts { get; set; }
        //public virtual DbSet<UserClaim> UserClaims { get; set; }
        public virtual DbSet<UserFoto> UserFotos { get; set; }
        //public virtual DbSet<UserLogin> UserLogins { get; set; }
        //public virtual DbSet<UserLoginAttempt> UserLoginAttempts { get; set; }
        //public virtual DbSet<UserNotification> UserNotifications { get; set; }
        //public virtual DbSet<UserOrganizationUnit> UserOrganizationUnits { get; set; }
        //public virtual DbSet<UserRole> UserRoles { get; set; }
        //public virtual DbSet<UserToken> UserTokens { get; set; }
        public virtual DbSet<Usuar> Usuar { get; set; }
        //public virtual DbSet<WebhookEvent> WebhookEvents { get; set; }
        //public virtual DbSet<WebhookSendAttempt> WebhookSendAttempts { get; set; }
        //public virtual DbSet<WebhookSubscription> WebhookSubscriptions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Ignore<IdentityUserLogin<string>>();
            //modelBuilder.Ignore<IdentityUserRole<string>>();
            //modelBuilder.Ignore<IdentityUserClaim<string>>();
            //modelBuilder.Ignore<IdentityUserToken<string>>();
            //modelBuilder.Ignore<IdentityUser<string>>();
            //modelBuilder.Ignore<>();

            base.OnModelCreating(modelBuilder);

            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Acesso>(entity =>
            {
                entity.HasKey(e => e.Acessosstamp)
                    .HasName("PK_acessos_usuar");

                entity.ToTable("acessos");

                entity.Property(e => e.Acessosstamp)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("acessosstamp")
                    .IsFixedLength(true);

                entity.Property(e => e.Altera).HasColumnName("altera");

                entity.Property(e => e.Apaga).HasColumnName("apaga");

                entity.Property(e => e.Cancela).HasColumnName("cancela");

                entity.Property(e => e.CodMaincurso).HasColumnType("numeric(3, 0)");

                entity.Property(e => e.Ctrlalter).HasColumnName("ctrlalter");

                entity.Property(e => e.Ctrldel).HasColumnName("ctrldel");

                entity.Property(e => e.Descricao)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Ecran)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ecran")
                    .IsFixedLength(true);

                entity.Property(e => e.Imprimir).HasColumnName("imprimir");

                entity.Property(e => e.Intro).HasColumnName("intro");

                entity.Property(e => e.Nordem)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("nordem");

                entity.Property(e => e.Numinterno)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("numinterno");

                entity.Property(e => e.Pacote)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("pacote");

                entity.Property(e => e.Sigla)
                    .IsRequired()
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("sigla")
                    .IsFixedLength(true);

                entity.Property(e => e.Superv).HasColumnName("superv");

                entity.Property(e => e.Tipo)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("tipo");

                entity.Property(e => e.Userchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userchave");

                entity.Property(e => e.Ver).HasColumnName("ver");

                entity.HasOne(d => d.UserchaveNavigation)
                    .WithMany(p => p.Acessos)
                    .HasForeignKey(d => d.Userchave)
                    .HasConstraintName("fk_acessos_usuar");
            });

            modelBuilder.Entity<AntigoCombLingua>(entity =>
            {
                

                entity.HasKey(e => e.AntigoCombLinguaStamp)
                    .HasName("AntigoCombLingua_pk");

                entity.ToTable("AntigoCombLingua");

                entity.Property(e => e.AntigoCombLinguaStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("antigoCombLinguaStamp");

                entity.Property(e => e.AntigoCombatenteStamp)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("antigoCombatenteStamp");

                entity.Property(e => e.Comp)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("comp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Escrita)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("escrita")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Fala)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("fala")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Leitura)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("leitura")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Lingua)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("lingua");

                entity.Property(e => e.Materna)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("materna")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.AntigoCombatenteStampNavigation)
                    .WithMany(p => p.AntigoCombLinguas)
                    .HasForeignKey(d => d.AntigoCombatenteStamp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("AntigoCombLingua_AntigoCombatente_fk");
            });

            modelBuilder.Entity<AntigoCombatente>(entity =>
            {
               
                entity.HasKey(e => e.AntigoCombatenteStamp)
                    .HasName("AntigoCombatente_pk");

                entity.ToTable("AntigoCombatente");

                entity.Property(e => e.AntigoCombatenteStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("antigoCombatenteStamp");

                entity.Property(e => e.Arma)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("arma")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CodCombatente)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codCombatente");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DataIncorp)
                    .HasColumnType("datetime")
                    .HasColumnName("dataIncorp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DataJuramentoBandeira)
                    .HasColumnType("datetime")
                    .HasColumnName("dataJuramentoBandeira")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DataNasc)
                    .HasColumnType("datetime")
                    .HasColumnName("dataNasc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DataPassagemDisponibilidade)
                    .HasColumnType("datetime")
                    .HasColumnName("dataPassagemDisponibilidade")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnderecoFamiliar)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("enderecoFamiliar")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Especialidade)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("especialidade")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EstadoCivil)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("estadoCivil")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NivelAcademico)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("nivelAcademico")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("nome");

                entity.Property(e => e.NrCartao)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("nrCartao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Orgao)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("orgao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Patente)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("patente")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ProcedenciaSocial)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("procedenciaSocial")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ProvRec)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("provRec")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Sexo)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("sexo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Unidade)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("unidade")
                    .HasDefaultValueSql("('')");
            });
            

            modelBuilder.Entity<Auxiliar>(entity =>
            {
                entity.HasKey(e => e.Auxiliarchave)
                    .HasName("PK__auxiliar__4CC2C888F6D757D0");

                entity.ToTable("auxiliar");

                entity.Property(e => e.Auxiliarchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("auxiliarchave");

                entity.Property(e => e.Codigo)
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("codigo");

                entity.Property(e => e.Descricao)
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Tabela)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("tabela");
            });

           

            modelBuilder.Entity<Centrinst>(entity =>
            {
                entity.HasKey(e => e.Codcentrinst);

                entity.ToTable("centrinst");

                entity.Property(e => e.Codcentrinst)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codcentrinst");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");
            });

            modelBuilder.Entity<ConfiguracaoMapaSituacao>(entity =>
            {
                entity.HasKey(e => e.ConfiguracaoMapaSituacaoStamp)
                    .HasName("ConfiguracaoMapaSituacao_pk");

                entity.ToTable("ConfiguracaoMapaSituacao");

                entity.Property(e => e.ConfiguracaoMapaSituacaoStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("configuracaoMapaSituacaoStamp");

                entity.Property(e => e.CodConfiguracaoMapaSituacao)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codConfiguracaoMapaSituacao");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ConheDesportivo>(entity =>
            {
                entity.HasKey(e => e.ConheDesportivochave);

                entity.ToTable("conheDesportivo");

                entity.Property(e => e.ConheDesportivochave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("conheDesportivochave");

                entity.Property(e => e.Datafim)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("datafim");

                entity.Property(e => e.Datainicio)
                    .HasColumnType("datetime")
                    .HasColumnName("datainicio");

                entity.Property(e => e.Instituicao)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("instituicao");

                entity.Property(e => e.Mancchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.Property(e => e.NomeDesporto)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nomeDesporto");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.ConheDesportivos)
                    .HasForeignKey(d => d.Mancchave)
                    .HasConstraintName("Fk_conheDesportivo_mancebo");
            });

            modelBuilder.Entity<ConheTecnico>(entity =>
            {
                entity.HasKey(e => e.ConheTecnicochave);

                entity.ToTable("conheTecnico");

                entity.Property(e => e.ConheTecnicochave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("conheTecnicochave");

                entity.Property(e => e.Datafim)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("datafim");

                entity.Property(e => e.Datainicio)
                    .HasColumnType("datetime")
                    .HasColumnName("datainicio");

                entity.Property(e => e.Instituicao)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("instituicao");

                entity.Property(e => e.Mancchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.Property(e => e.Nome)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nome");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.ConheTecnicos)
                    .HasForeignKey(d => d.Mancchave)
                    .HasConstraintName("Fk_conheTecnico_mancebo");
            });

            modelBuilder.Entity<Contacto>(entity =>
            {
                entity.HasKey(e => e.Contchave);

                entity.ToTable("contacto");

                entity.Property(e => e.Contchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("contchave");

                entity.Property(e => e.Codcontacto)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codcontacto");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Padrao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("padrao");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.Property(e => e.Tipocontacto)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("tipocontacto");

                entity.HasOne(d => d.ContchaveNavigation)
                    .WithOne(p => p.Contacto)
                    .HasForeignKey<Contacto>(d => d.Contchave)
                    .HasConstraintName("FK_contacto_mancebo");
            });

            modelBuilder.Entity<Contrato>(entity =>
            {
                entity.HasKey(e => e.Contractochave)
                    .HasName("PK_contracto");

                entity.ToTable("contrato");

                entity.Property(e => e.Contractochave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("contractochave");

                entity.Property(e => e.DataAssinatura)
                    .HasColumnType("datetime")
                    .HasColumnName("dataAssinatura");

                entity.Property(e => e.LocalRealizacao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("localRealizacao");

                entity.Property(e => e.Nomecontrato)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nomecontrato");

                entity.Property(e => e.Recenchave)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.RecenchaveNavigation)
                    .WithMany(p => p.Contratos)
                    .HasForeignKey(d => d.Recenchave)
                    .HasConstraintName("Fk_Recen_Contrato");
            });

            modelBuilder.Entity<Controlo>(entity =>
            {
                entity.HasKey(e => e.Controlochave);

                entity.ToTable("controlo");

                entity.Property(e => e.Controlochave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("controlochave");

                entity.Property(e => e.Codcontrolo)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codcontrolo");

                entity.Property(e => e.Data)
                    .HasColumnType("datetime")
                    .HasColumnName("data");

                entity.Property(e => e.Formulario)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("formulario");

                entity.Property(e => e.Login)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("login");

                entity.Property(e => e.Obsevacao)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("obsevacao");

                entity.Property(e => e.Userchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userchave");

                entity.HasOne(d => d.UserchaveNavigation)
                    .WithMany(p => p.Controlos)
                    .HasForeignKey(d => d.Userchave)
                    .HasConstraintName("FK_controlo");
            });

            modelBuilder.Entity<ControloUserFormulario>(entity =>
            {
                entity.HasKey(e => e.ControloUserFormularioStamp)
                    .HasName("ControloUserFormulario_Pk");

                entity.ToTable("ControloUserFormulario");

                entity.Property(e => e.ControloUserFormularioStamp)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("controloUserFormularioStamp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CodControloUserFormulario)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codControloUserFormulario");

                entity.Property(e => e.ComputerName)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("computerName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ContaStatus)
                    .IsRequired()
                    .HasColumnName("contaStatus")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DescricaoFormulario)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("descricaoFormulario")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FechoFormulario)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("fechoFormulario")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.HoraEntrada)
                    .IsRequired()
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("horaEntrada")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.HoraSaida)
                    .IsRequired()
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("horaSaida")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.InicioFormulario)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("inicioFormulario")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NomeFormulario)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nomeFormulario")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NomeUser)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nomeUser")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TextFormulario)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("textFormulario")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Userchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userchave")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.UserchaveNavigation)
                    .WithMany(p => p.ControloUserFormularios)
                    .HasForeignKey(d => d.Userchave)
                    .HasConstraintName("ControloUserFormulario_Usuar_fk");
            });

            modelBuilder.Entity<Cprm>(entity =>
            {
                entity.HasKey(e => e.Provchave)
                    .HasName("cprm_prov_pk");

                entity.ToTable("cprm");

                entity.Property(e => e.Provchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("provchave");

                entity.Property(e => e.Codcprm)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codcprm");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("email")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Localizacao)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("localizacao");

                entity.Property(e => e.NrRuaAvenida)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("nr_rua_avenida")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Telefax)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("telefax")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Telefone)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("telefone")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.ProvchaveNavigation)
                    .WithOne(p => p.Cprm)
                    .HasForeignKey<Cprm>(d => d.Provchave)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("cprm_prov_fk");
            });

            modelBuilder.Entity<Cra>(entity =>
            {
                entity.HasKey(e => e.Crachave);

                entity.ToTable("cra");

                entity.Property(e => e.Crachave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("crachave");

                entity.Property(e => e.Accao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("accao");

                entity.Property(e => e.Data)
                    .HasColumnType("datetime")
                    .HasColumnName("data");

                entity.Property(e => e.Formulario)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("formulario");

                entity.Property(e => e.Login)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("login");

                entity.Property(e => e.Origchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("origchave");
            });

            modelBuilder.Entity<Curso>(entity =>
            {
                entity.HasKey(e => e.Cursochave);

                entity.ToTable("curso");

                entity.Property(e => e.Cursochave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("cursochave")
                    .IsFixedLength(true);

                entity.Property(e => e.Codigo)
                    .HasColumnType("decimal(5, 0)")
                    .HasColumnName("codigo");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.Property(e => e.Militar).HasColumnName("militar");
            });

            modelBuilder.Entity<Declaracao>(entity =>
            {
                entity.HasKey(e => e.DeclaracaoStamp)
                    .HasName("Declaracao_Pk");

                entity.ToTable("Declaracao");

                entity.Property(e => e.DeclaracaoStamp)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("declaracaoStamp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ActualSistemaOrigem)
                    .IsRequired()
                    .HasColumnName("actualSistemaOrigem")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CodDeclaracao)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codDeclaracao");

                entity.Property(e => e.CodDeclaracaoSobRegisto)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codDeclaracaoSobRegisto");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CprmImpressao)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("cprmImpressao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CprmOrigem)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("cprmOrigem")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DeclaracaoNo)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("declaracaoNo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DescricaoDeclaracao)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("descricaoDeclaracao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Destinatario)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("destinatario")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Mancchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.Property(e => e.NrDeclaracaoProvincial)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nrDeclaracaoProvincial")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TipoDeclaracao)
                    .HasColumnName("tipoDeclaracao")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<Desp>(entity =>
            {
                entity.HasKey(e => e.Despchave);

                entity.ToTable("desp");

                entity.Property(e => e.Despchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("despchave");

                entity.Property(e => e.Classif)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("classif");

                entity.Property(e => e.Coddesp)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("coddesp");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");
            });

            modelBuilder.Entity<Desporto>(entity =>
            {
                entity.HasKey(e => e.Desportochave);

                entity.ToTable("desporto");

                entity.Property(e => e.Desportochave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("desportochave")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Descricao)
                    .HasColumnName("descricao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Mancchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Obsevacao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("obsevacao")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.Desportos)
                    .HasForeignKey(d => d.Mancchave)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_desporto_mancebo");
            });

            modelBuilder.Entity<DispositivoInformatico>(entity =>
            {
                entity.HasKey(e => e.DispositivoStamp)
                    .HasName("DispositivoInformatico_Pk");

                entity.ToTable("DispositivoInformatico");

                entity.HasIndex(e => e.EnderecoMacEthernet, "DispositivoInformatico_Uq_MacEthernet")
                    .IsUnique();

                entity.HasIndex(e => e.EnderecoMacWifi, "DispositivoInformatico_Uq_MacWifi")
                    .IsUnique();

                entity.HasIndex(e => e.IpAddress, "DispositivoInformatico_Uq_ipAddress")
                    .IsUnique();

                entity.Property(e => e.DispositivoStamp)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("dispositivoStamp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Celular)
                    .IsRequired()
                    .HasColumnName("celular")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CodDispositivo)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codDispositivo");

                entity.Property(e => e.Computador)
                    .IsRequired()
                    .HasColumnName("computador")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ComputerAndUsername)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("computerAndUsername")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("cprm");

                entity.Property(e => e.DispositivoDescricao)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("dispositivoDescricao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnderecoMacEthernet)
                    .IsRequired()
                    .HasMaxLength(17)
                    .IsUnicode(false)
                    .HasColumnName("enderecoMacEthernet")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnderecoMacWifi)
                    .IsRequired()
                    .HasMaxLength(17)
                    .IsUnicode(false)
                    .HasColumnName("enderecoMacWifi")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Funciona)
                    .IsRequired()
                    .HasColumnName("funciona")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.HdDispositivo)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("hdDispositivo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.IpAddress)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ipAddress")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MarcaDispositivo)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("marcaDispositivo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NomeUtilizador)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("nomeUtilizador")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.RamDispositivo)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ramDispositivo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SenhaDispositivo)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("senhaDispositivo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Servidor)
                    .IsRequired()
                    .HasColumnName("servidor")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SoDispositivo)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("soDispositivo")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<Dist>(entity =>
            {
                entity.HasKey(e => e.Distchave);

                entity.ToTable("dist");

                entity.Property(e => e.Distchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("distchave");

                entity.Property(e => e.Coddist)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("coddist");

                entity.Property(e => e.Codprov)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprov");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Provchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("provchave")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.ProvchaveNavigation)
                    .WithMany(p => p.Dists)
                    .HasForeignKey(d => d.Provchave)
                    .HasConstraintName("FK_dist_prov");
            });

            modelBuilder.Entity<Doc>(entity =>
            {
                entity.HasKey(e => e.Docchave);

                entity.ToTable("docs");

                entity.Property(e => e.Docchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("docchave")
                    .IsFixedLength(true);

                entity.Property(e => e.Bi).HasColumnName("bi");

                entity.Property(e => e.Codigo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("codigo");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("descricao")
                    .IsFixedLength(true);
            });

            modelBuilder.Entity<Documentofirm>(entity =>
            {
                entity.HasKey(e => e.Docfirmchave)
                    .HasName("Docfirm_Pk");

                entity.ToTable("Documentofirm");

                entity.Property(e => e.Docfirmchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("docfirmchave");

                entity.Property(e => e.Caminho)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("caminho");

                entity.Property(e => e.Firm).HasColumnName("firm");

                entity.Property(e => e.Mancchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.Property(e => e.Qadata)
                    .HasColumnType("datetime")
                    .HasColumnName("qadata");

                entity.Property(e => e.Qcdata)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdata");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.Documentofirms)
                    .HasForeignKey(d => d.Mancchave)
                    .HasConstraintName("Documentofirm_mancebo_Fk");
            });
            

            modelBuilder.Entity<Email>(entity =>
            {
                entity.HasKey(e => e.Emailchave)
                    .HasName("Email_Pk");

                entity.ToTable("Email");

                entity.Property(e => e.Emailchave)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("emailchave");

                entity.Property(e => e.Emailendereco)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("emailendereco");

                entity.Property(e => e.Userchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userchave");

                entity.HasOne(d => d.UserchaveNavigation)
                    .WithMany(p => p.Emails)
                    .HasForeignKey(d => d.Userchave)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("Email_Usuar");
            });

            modelBuilder.Entity<Empmodulo>(entity =>
            {
                entity.HasKey(e => e.Empmodulochave);

                entity.ToTable("empmodulo");

                entity.Property(e => e.Empmodulochave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("empmodulochave");

                entity.Property(e => e.Codigo)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codigo");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Sigla)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("sigla");

                entity.Property(e => e.Userchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userchave");

                entity.HasOne(d => d.UserchaveNavigation)
                    .WithMany(p => p.Empmodulos)
                    .HasForeignKey(d => d.Userchave)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_userchave_empmodulo");
            });

            modelBuilder.Entity<Entid>(entity =>
            {
                entity.HasKey(e => e.Codentid);

                entity.ToTable("entid");

                entity.Property(e => e.Codentid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codentid");

                entity.Property(e => e.Funcao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("funcao");

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nome");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.Property(e => e.Tipo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("tipo");
            });


            modelBuilder.Entity<Especialidade>(entity =>
            {
                entity.HasKey(e => e.EspecialidadeStamp)
                    .HasName("Especialidade_Pk");

                entity.ToTable("Especialidade");

                entity.Property(e => e.EspecialidadeStamp)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("especialidadeStamp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CodEspecialidade)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codEspecialidade");

                entity.Property(e => e.CodigoEspecial)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("codigoEspecial")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("descricao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Familia)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("familia")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Fge)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("fge")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Grupo)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("grupo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OrgaoStamp)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("orgaoStamp");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Ramo)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ramo")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.OrgaoStampNavigation)
                    .WithMany(p => p.Especialidades)
                    .HasForeignKey(d => d.OrgaoStamp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("Especialidade_Orgao_fk");
            });

            modelBuilder.Entity<Exclin>(entity =>
            {
                entity.HasKey(e => e.Exclinchave);

                entity.ToTable("exclin");

                entity.Property(e => e.Exclinchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("exclinchave");

                entity.Property(e => e.Codexclin)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codexclin");

                entity.Property(e => e.Conshosp)
                    .HasColumnType("datetime")
                    .HasColumnName("conshosp");

                entity.Property(e => e.Cotmed)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cotmed");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Medico)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("medico");

                entity.Property(e => e.Proparut)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("proparut");

                entity.Property(e => e.Propresinspmed)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("propresinspmed");

                entity.HasOne(d => d.ExclinchaveNavigation)
                    .WithOne(p => p.Exclin)
                    .HasForeignKey<Exclin>(d => d.Exclinchave)
                    .HasConstraintName("FK_exclin_pics");
            });

            modelBuilder.Entity<ExmeMedicAux>(entity =>
            {
                entity.HasKey(e => e.ExmeMedicAuxchave);

                entity.ToTable("exmeMedicAux");

                entity.Property(e => e.ExmeMedicAuxchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("exmeMedicAuxchave");

                entity.Property(e => e.AcuiAudt)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("acuiAudt");

                entity.Property(e => e.AcuidAmbComOcu)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("acuidAmbComOcu");

                entity.Property(e => e.AcuidAmbSemOcu)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("acuidAmbSemOcu");

                entity.Property(e => e.AcuidOdcomOcu)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("acuidODComOcu");

                entity.Property(e => e.AcuidOdsemOcu)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("acuidODSemOcu");

                entity.Property(e => e.AcuidOecomOcu)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("acuidOEComOcu");

                entity.Property(e => e.AcuidOesemOcu)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("acuidOESemOcu");

                entity.Property(e => e.ConsultHospital)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("consultHospital");

                entity.Property(e => e.CotasMedicasA)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("cotasMedicasA");

                entity.Property(e => e.CotasMedicasE)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("cotasMedicasE");

                entity.Property(e => e.CotasMedicasG)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("cotasMedicasG");

                entity.Property(e => e.CotasMedicasI)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("cotasMedicasI");

                entity.Property(e => e.CotasMedicasS)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("cotasMedicasS");

                entity.Property(e => e.CotasMedicasV)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("cotasMedicasV");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Desnutricao)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("desnutricao");

                entity.Property(e => e.ExamDent)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("examDent");

                entity.Property(e => e.Fonacao)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("fonacao");

                entity.Property(e => e.LesoesActuais)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("lesoesActuais");

                entity.Property(e => e.NomeMedico)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nomeMedico");

                entity.Property(e => e.Obesidade)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("obesidade");

                entity.Property(e => e.Picschave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("picschave");

                entity.Property(e => e.PormenorizExame)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("pormenorizExame");

                entity.Property(e => e.PressApoEfMax)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("pressApoEfMax");

                entity.Property(e => e.PressApoEfMin)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("pressApoEfMin");

                entity.Property(e => e.PressRepoMax)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("pressRepoMax");

                entity.Property(e => e.PressRepoMin)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("pressRepoMin");

                entity.Property(e => e.PropostAutiliz)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("propostAUtiliz");

                entity.Property(e => e.PropostResulMed)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("propostResulMed");

                entity.Property(e => e.Pulso1AposEsforc)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("pulso1AposEsforc");

                entity.Property(e => e.PulsoAposEsfor)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("pulsoAposEsfor");

                entity.Property(e => e.PulsoRepouso)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("pulsoRepouso");

                entity.Property(e => e.SensCromet)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("sensCromet");

                entity.HasOne(d => d.PicschaveNavigation)
                    .WithMany(p => p.ExmeMedicAuxes)
                    .HasForeignKey(d => d.Picschave)
                    .HasConstraintName("fk_exmeMedicAux_pics");
            });
            

            modelBuilder.Entity<FerimentoContusao>(entity =>
            {
                entity.HasKey(e => e.FerimentoContusaoStamp)
                    .HasName("FerimentoContusao_pk");

                entity.ToTable("FerimentoContusao");

                entity.Property(e => e.FerimentoContusaoStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ferimentoContusaoStamp");

                entity.Property(e => e.AntigoCombatenteStamp)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("antigoCombatenteStamp");

                entity.Property(e => e.DescricaoFerrimento)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("descricaoFerrimento");

                entity.HasOne(d => d.AntigoCombatenteStampNavigation)
                    .WithMany(p => p.FerimentoContusaos)
                    .HasForeignKey(d => d.AntigoCombatenteStamp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FerimentoContusao_AntigoCombatente_fk");
            });

            modelBuilder.Entity<Formac>(entity =>
            {
                entity.HasKey(e => e.Formacchave);

                entity.ToTable("formac");

                entity.Property(e => e.Formacchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("formacchave");

                entity.Property(e => e.Anofomacao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("anofomacao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Codformac)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codformac");

                entity.Property(e => e.Curso)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("curso");

                entity.Property(e => e.Datafim)
                    .HasColumnType("datetime")
                    .HasColumnName("datafim");

                entity.Property(e => e.Datainic)
                    .HasColumnType("datetime")
                    .HasColumnName("datainic");

                entity.Property(e => e.Duracao)
                    .HasColumnName("duracao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Instit)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("instit");

                entity.Property(e => e.Mancchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Nivel)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nivel");

                entity.Property(e => e.Paisformac)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("paisformac");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.Formacs)
                    .HasForeignKey(d => d.Mancchave)
                    .HasConstraintName("FK_formac_mancebo");
            });

            modelBuilder.Entity<Imenu>(entity =>
            {
                entity.HasKey(e => e.ImenuStamp)
                    .HasName("IMenuStamp_pk");

                entity.ToTable("IMenu");

                entity.Property(e => e.ImenuStamp).HasColumnName("IMenuStamp");

                entity.Property(e => e.Icon)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("icon")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.RouterLink)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("routerLink");

                entity.Property(e => e.Text)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("text")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ImenuItem>(entity =>
            {
                entity.HasKey(e => e.ImenuItemStamp)
                    .HasName("IMenuItem_pk");

                entity.ToTable("IMenuItem");

                entity.Property(e => e.ImenuItemStamp).HasColumnName("IMenuItemStamp");

                entity.Property(e => e.Icon)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("icon")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ImenuStamp).HasColumnName("IMenuStamp");

                entity.Property(e => e.RouterLink)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("routerLink");

                entity.Property(e => e.Text)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("text")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.ImenuStampNavigation)
                    .WithMany(p => p.ImenuItems)
                    .HasForeignKey(d => d.ImenuStamp)
                    .HasConstraintName("IMenuItem_Menu_fk");
            });

            modelBuilder.Entity<Junta>(entity =>
            {
                entity.HasKey(e => e.Juntachave);

                entity.ToTable("junta");

                entity.Property(e => e.Juntachave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("juntachave");

                entity.Property(e => e.Funcao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("funcao");

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nome");

                entity.Property(e => e.Picschave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("picschave");

                entity.HasOne(d => d.PicschaveNavigation)
                    .WithMany(p => p.Junta)
                    .HasForeignKey(d => d.Picschave)
                    .HasConstraintName("fk_junta_pics");
            });

            modelBuilder.Entity<Language>(entity =>
            {
                entity.Property(e => e.DisplayName)
                    .IsRequired()
                    .HasMaxLength(64);

                entity.Property(e => e.Icon).HasMaxLength(128);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(128);
            });


            modelBuilder.Entity<Ling>(entity =>
            {
                entity.HasKey(e => e.Lingchave);

                entity.ToTable("ling");

                entity.Property(e => e.Lingchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("lingchave");

                entity.Property(e => e.Codling)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codling");

                entity.Property(e => e.Compreen)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("compreen");

                entity.Property(e => e.Escr)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("escr");

                entity.Property(e => e.Fala)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("fala");

                entity.Property(e => e.Leit)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("leit");

                entity.Property(e => e.Lingnome)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("lingnome");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.HasOne(d => d.LingchaveNavigation)
                    .WithOne(p => p.Ling)
                    .HasForeignKey<Ling>(d => d.Lingchave)
                    .HasConstraintName("FK_ling_mancebo");
            });

            modelBuilder.Entity<Localid>(entity =>
            {
                entity.HasKey(e => e.Localidchave);

                entity.ToTable("localid");

                entity.Property(e => e.Localidchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("localidchave");

                entity.Property(e => e.Codlocalid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codlocalid");

                entity.Property(e => e.Codpad)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codpad");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Padchave)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("padchave")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.HasOne(d => d.PadchaveNavigation)
                    .WithMany(p => p.Localids)
                    .HasForeignKey(d => d.Padchave)
                    .HasConstraintName("FK_localid_pad");
            });

            modelBuilder.Entity<Mancdoc>(entity =>
            {
                entity.HasKey(e => e.Mancdocchave);

                entity.ToTable("mancdoc");

                entity.Property(e => e.Mancdocchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("mancdocchave")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Classe)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("classe");

                entity.Property(e => e.Coddoc)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("coddoc");

                entity.Property(e => e.Dataemis)
                    .HasColumnType("datetime")
                    .HasColumnName("dataemis");

                entity.Property(e => e.Datavalid)
                    .HasColumnType("datetime")
                    .HasColumnName("datavalid");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Localemis)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("localemis");

                entity.Property(e => e.Mancchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.Property(e => e.Numdoc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("numdoc");

                entity.Property(e => e.TipoCartaConducao).HasColumnName("tipoCartaConducao");

                entity.Property(e => e.Tipodoc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("tipodoc");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.Mancdocs)
                    .HasForeignKey(d => d.Mancchave)
                    .HasConstraintName("FK_doc_mancebo");
            });

            modelBuilder.Entity<Mancebo>(entity =>
            {
                entity.HasKey(e => e.Mancchave);

                entity.ToTable("mancebo");

                entity.HasIndex(e => e.Nim, "uk_nim")
                    .IsUnique();

                entity.Property(e => e.Mancchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.Property(e => e.Altura)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("altura");

                entity.Property(e => e.Anodesmobilizacao)
                    .HasColumnType("datetime")
                    .HasColumnName("anodesmobilizacao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Anoincorp)
                    .HasColumnType("datetime")
                    .HasColumnName("anoincorp");

                entity.Property(e => e.Bi)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("bi")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Calcado)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("calcado");

                entity.Property(e => e.CeduloPessoal)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ceduloPessoal")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Cibm)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("cibm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Codcprm)
                    .IsRequired()
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("codcprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Codmanc)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codmanc");

                entity.Property(e => e.Codmdist)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codmdist");

                entity.Property(e => e.Codmlocalid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codmlocalid");

                entity.Property(e => e.Codmpadm)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codmpadm");

                entity.Property(e => e.Codmpais)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codmpais");

                entity.Property(e => e.Codmprov)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codmprov");

                entity.Property(e => e.Codndist)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codndist");

                entity.Property(e => e.Codnivel)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("codnivel");

                entity.Property(e => e.Codnlocalid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codnlocalid");

                entity.Property(e => e.Codnpad)
                    .HasColumnType("numeric(12, 0)")
                    .HasColumnName("codnpad");

                entity.Property(e => e.Codnpadm)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codnpadm");

                entity.Property(e => e.Codnpais)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codnpais");

                entity.Property(e => e.Codnprov)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codnprov");

                entity.Property(e => e.Codprdist)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprdist");

                entity.Property(e => e.Codprlocalid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprlocalid");

                entity.Property(e => e.Codprpadm)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprpadm");

                entity.Property(e => e.Codprpais)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprpais");

                entity.Property(e => e.Codprprov)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprprov");

                entity.Property(e => e.Codsit)
                    .HasColumnType("numeric(12, 0)")
                    .HasColumnName("codsit");

                entity.Property(e => e.Conjugue)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cprm");

                entity.Property(e => e.Curso)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("curso")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Datanasc)
                    .HasColumnType("datetime")
                    .HasColumnName("datanasc");

                entity.Property(e => e.Destino)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("destino")
                    .HasDefaultValueSql("(' ')");

                entity.Property(e => e.Email)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("email")
                    .IsFixedLength(true);

                entity.Property(e => e.Encfamil)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("encfamil");

                entity.Property(e => e.EspecialidadeMilitar)
                    .IsRequired()
                    .HasMaxLength(280)
                    .IsUnicode(false)
                    .HasColumnName("especialidadeMilitar")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Estcivil)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("estcivil");

                entity.Property(e => e.Filhos)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("filhos");

                entity.Property(e => e.FotoMacebo)
                    .HasColumnType("image")
                    .HasColumnName("fotoMacebo");

                entity.Property(e => e.Gruposang)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("gruposang");

                entity.Property(e => e.Gsangue)
                    .IsRequired()
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("gsangue")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.Property(e => e.Idadincorp)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("idadincorp");

                entity.Property(e => e.Mae)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("mae");

                entity.Property(e => e.Mdist)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mdist");

                entity.Property(e => e.Mlocalid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mlocalid");

                entity.Property(e => e.Morada)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("morada")
                    .IsFixedLength(true);

                entity.Property(e => e.Morncasa)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("morncasa")
                    .IsFixedLength(true);

                entity.Property(e => e.Morquart)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("morquart")
                    .IsFixedLength(true);

                entity.Property(e => e.Mpadm)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mpadm");

                entity.Property(e => e.Mpais)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mpais");

                entity.Property(e => e.Mprov)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mprov");

                entity.Property(e => e.Nacional)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("nacional")
                    .IsFixedLength(true);

                entity.Property(e => e.Nasclocalid)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("nasclocalid")
                    .IsFixedLength(true);

                entity.Property(e => e.Nascpd)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("nascpd")
                    .IsFixedLength(true);

                entity.Property(e => e.Nascquart)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("nascquart")
                    .IsFixedLength(true);

                entity.Property(e => e.Ndist)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ndist");

                entity.Property(e => e.Nim).HasColumnName("NIM");

                entity.Property(e => e.Niveltec)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("niveltec")
                    .IsFixedLength(true);

                entity.Property(e => e.Nlocalid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nlocalid");

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nome");

                entity.Property(e => e.Npadm)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("npadm");

                entity.Property(e => e.Npais)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("npais");

                entity.Property(e => e.Nprov)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nprov");

                entity.Property(e => e.Nuit)
                    .HasColumnType("numeric(12, 0)")
                    .HasColumnName("nuit");

                entity.Property(e => e.Obsidade)
                    .HasColumnType("numeric(5, 2)")
                    .HasColumnName("obsidade");

                entity.Property(e => e.Opcaoanoincorporacao)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("opcaoanoincorporacao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OrdemServico)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ordemServico")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OrgaoDescricao)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("orgaoDescricao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OrgaoStamp)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("orgaoStamp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Pai)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("pai");

                entity.Property(e => e.Pais)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("pais")
                    .IsFixedLength(true);

                entity.Property(e => e.Patente)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("patente")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Peso)
                    .HasColumnType("numeric(5, 3)")
                    .HasColumnName("peso");

                entity.Property(e => e.Prdist)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prdist");

                entity.Property(e => e.Prlocalid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prlocalid");

                entity.Property(e => e.Prpadm)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prpadm");

                entity.Property(e => e.Prpais)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prpais");

                entity.Property(e => e.Prprov)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prprov");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.Property(e => e.Recens)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("recens");

                entity.Property(e => e.Sexo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("sexo")
                    .IsFixedLength(true);

                entity.Property(e => e.Situacao)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("situacao")
                    .IsFixedLength(true);

                entity.Property(e => e.Talao)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("talao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Telef)
                    .HasColumnType("numeric(12, 0)")
                    .HasColumnName("telef");

                entity.Property(e => e.Telef2)
                    .HasColumnType("numeric(12, 0)")
                    .HasColumnName("telef2");

                entity.Property(e => e.Teste)
                    .HasColumnType("numeric(5, 2)")
                    .HasColumnName("teste");

                entity.Property(e => e.Tipconvoc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("tipconvoc");

                entity.Property(e => e.Turno)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("turno")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UnidadeDescricao)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("unidadeDescricao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UnidadeOrgaoStamp)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("unidadeOrgaoStamp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UnidadeSen)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("unidadeSen")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Volunt).HasColumnName("volunt");
            });

            modelBuilder.Entity<Mancfam>(entity =>
            {
                entity.HasKey(e => e.Mancfamchave)
                    .HasName("PK_Pefam");

                entity.ToTable("Mancfam");

                entity.Property(e => e.Mancfamchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("mancfamchave")
                    .IsFixedLength(true);

                entity.Property(e => e.Coddist)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("coddist");

                entity.Property(e => e.Codpad)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codpad");

                entity.Property(e => e.Codprov)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("codprov");

                entity.Property(e => e.Contact).HasColumnName("contact");

                entity.Property(e => e.Contacto)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("contacto")
                    .IsFixedLength(true);

                entity.Property(e => e.Dist)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("dist")
                    .IsFixedLength(true);

                entity.Property(e => e.Grau)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("grau")
                    .IsFixedLength(true);

                entity.Property(e => e.Mancchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.Property(e => e.Morada)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("morada")
                    .IsFixedLength(true);

                entity.Property(e => e.Ncasa)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ncasa")
                    .IsFixedLength(true);

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("nome")
                    .IsFixedLength(true);

                entity.Property(e => e.Pad)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("pad")
                    .IsFixedLength(true);

                entity.Property(e => e.Prov)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("prov")
                    .IsFixedLength(true);

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.Mancfams)
                    .HasForeignKey(d => d.Mancchave)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Mancfam_mancebo");
            });

            modelBuilder.Entity<Manclingua>(entity =>
            {
                entity.HasKey(e => e.Manclinguastamp);

                entity.ToTable("Manclingua");

                entity.Property(e => e.Manclinguastamp)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Comp)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Escrita)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Fala)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Leitura)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Lingua)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Mancchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.Manclinguas)
                    .HasForeignKey(d => d.Mancchave)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK__Manclingu__mancc__2BC97F7C");
            });

            modelBuilder.Entity<MensagemSms>(entity =>
            {
                entity.HasKey(e => e.MensagemSmsStamp)
                    .HasName("MilDoc_Mil");

                entity.Property(e => e.MensagemSmsStamp)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("mensagemSmsStamp");

                entity.Property(e => e.CodMensagemSms)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codMensagemSms");

                entity.Property(e => e.Mensagem)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("mensagem")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TipoSituacao)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("tipoSituacao");
            });

            modelBuilder.Entity<Menu>(entity =>
            {
                entity.HasKey(e => e.IdMenu)
                    .HasName("PK__Menu__C26AF483439BC035");

                entity.ToTable("Menu");

                entity.Property(e => e.IdMenu).HasColumnName("idMenu");

                entity.Property(e => e.Icon)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("icon");

                entity.Property(e => e.Nome)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nome");

                entity.Property(e => e.Url)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("url");
            });

            modelBuilder.Entity<MenuRol>(entity =>
            {
                entity.HasKey(e => e.IdMenuRol)
                    .HasName("PK__MenuRol__9D6D61A4481AE09B");

                entity.ToTable("MenuRol");

                entity.Property(e => e.IdMenuRol).HasColumnName("idMenuRol");

                entity.Property(e => e.IdMenu).HasColumnName("idMenu");

                entity.Property(e => e.RolStamp).HasColumnName("RolStamp");

                entity.HasOne(d => d.IdMenuNavigation)
                    .WithMany(p => p.MenuRols)
                    .HasForeignKey(d => d.IdMenu)
                    .HasConstraintName("FK__MenuRol__idMenu__1F6473EE");

                entity.HasOne(d => d.IdRolNavigation)
                    .WithMany(p => p.MenuRols)
                    .HasForeignKey(d => d.RolStamp)
                    .HasConstraintName("FK__MenuRol__idRol__20589827");
            });

            modelBuilder.Entity<MovimentoServicoMilitar>(entity =>
            {
                entity.HasKey(e => e.MovimentoServicoMilitarStamp)
                    .HasName("MovimentoServicoMilitar_pk");

                entity.ToTable("MovimentoServicoMilitar");

                entity.Property(e => e.MovimentoServicoMilitarStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("movimentoServicoMilitarStamp");

                entity.Property(e => e.AntigoCombatenteStamp)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("antigoCombatenteStamp");

                entity.Property(e => e.ApartirDe)
                    .HasColumnType("datetime")
                    .HasColumnName("apartirDe")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Ate)
                    .HasColumnType("datetime")
                    .HasColumnName("ate")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UnidadMilResponsabilidade)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("unidadMilResponsabilidade");

                entity.HasOne(d => d.AntigoCombatenteStampNavigation)
                    .WithMany(p => p.MovimentoServicoMilitars)
                    .HasForeignKey(d => d.AntigoCombatenteStamp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("MovimentoServicoMilitar_AntigoCombatente_fk");
            });

            modelBuilder.Entity<Nivel>(entity =>
            {
                entity.HasKey(e => e.Nivelchave);

                entity.ToTable("nivel");

                entity.Property(e => e.Nivelchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("nivelchave")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.Property(e => e.Codnivel)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codnivel");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");
            });
            
            modelBuilder.Entity<Ocorrencia>(entity =>
            {
                entity.HasKey(e => e.Ocorrenciaschave);

                entity.ToTable("ocorrencias");

                entity.Property(e => e.Ocorrenciaschave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ocorrenciaschave")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Datafim)
                    .HasColumnType("datetime")
                    .HasColumnName("datafim")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Datainicio)
                    .HasColumnType("datetime")
                    .HasColumnName("datainicio")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("descricao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Doc)
                    .IsRequired()
                    .HasColumnType("image")
                    .HasColumnName("doc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Mancchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Nim)
                    .HasColumnName("nim")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Obsevacao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("obsevacao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Tipo)
                    .HasColumnName("tipo")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.Ocorrencia)
                    .HasForeignKey(d => d.Mancchave)
                    .HasConstraintName("FK_ocorrencias_mancebo");
            });


            modelBuilder.Entity<Orgao>(entity =>
            {
                entity.HasKey(e => e.OrgaoStamp)
                    .HasName("Orgao_Pk");

                entity.ToTable("Orgao");

                entity.Property(e => e.OrgaoStamp)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("orgaoStamp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CodOrgao)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codOrgao");

                entity.Property(e => e.OrgaoDescricao)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("orgaoDescricao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<Orient>(entity =>
            {
                entity.HasKey(e => e.Orientchave);

                entity.ToTable("orient");

                entity.Property(e => e.Orientchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("orientchave");

                entity.Property(e => e.AreaUtiliz)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("areaUtiliz");

                entity.Property(e => e.CodOfOrient)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("codOfOrient");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DataprovComp)
                    .HasColumnType("datetime")
                    .HasColumnName("dataprovComp");

                entity.Property(e => e.EspPossEscalao)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("espPossEscalao");

                entity.Property(e => e.EspPossEspecialdad)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("espPossEspecialdad");

                entity.Property(e => e.EspcialdadOrient)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("espcialdadOrient");

                entity.Property(e => e.EspecialdadPrefer)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("especialdadPrefer");

                entity.Property(e => e.ForcEspec)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("forcEspec");

                entity.Property(e => e.NomeOfOrient)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nomeOfOrient");

                entity.Property(e => e.Orientacao)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("orientacao");

                entity.Property(e => e.Picschave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("picschave");

                entity.Property(e => e.RamsForcArmad)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ramsForcArmad");

                entity.Property(e => e.ReEntrevJustContIndc)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("reEntrevJustContIndc");

                entity.Property(e => e.ResultadClassific)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("resultadClassific");

                entity.Property(e => e.TurnoIncorp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("turnoIncorp");

                entity.Property(e => e.UnidadPref)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("unidadPref");

                entity.HasOne(d => d.PicschaveNavigation)
                    .WithMany(p => p.Orients)
                    .HasForeignKey(d => d.Picschave)
                    .HasConstraintName("fk_orient_pics");
            });

            modelBuilder.Entity<Pad>(entity =>
            {
                entity.HasKey(e => e.Padchave);

                entity.ToTable("pad");

                entity.Property(e => e.Padchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("padchave")
                    .IsFixedLength(true);

                entity.Property(e => e.Coddist)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("coddist");

                entity.Property(e => e.Codpad)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codpad");

                entity.Property(e => e.Distchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("distchave");

                entity.Property(e => e.Pad1)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("pad")
                    .IsFixedLength(true);

                entity.HasOne(d => d.DistchaveNavigation)
                    .WithMany(p => p.Pads)
                    .HasForeignKey(d => d.Distchave)
                    .HasConstraintName("FK_pad_dist");
            });

            modelBuilder.Entity<Padm>(entity =>
            {
                entity.HasKey(e => e.Padmchave);

                entity.ToTable("padm");

                entity.Property(e => e.Padmchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("padmchave");

                entity.Property(e => e.Codpadm)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codpadm");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");
            });

            modelBuilder.Entity<Paise>(entity =>
            {
                entity.HasKey(e => e.Paiseschave)
                    .HasName("PK__a_paises__AF9B40C50E17AFC7");

                entity.ToTable("paises");

                entity.Property(e => e.Paiseschave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("paiseschave")
                    .IsFixedLength(true);

                entity.Property(e => e.Codigo)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Defeito).HasColumnName("defeito");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Nacional)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("nacional")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ParticipCombateGuerrilha>(entity =>
            {
                entity.HasKey(e => e.ParticipCombateGuerrilhaStamp)
                    .HasName("ParticipCombateGuerrilha_pk");

                entity.ToTable("ParticipCombateGuerrilha");

                entity.Property(e => e.ParticipCombateGuerrilhaStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("participCombateGuerrilhaStamp");

                entity.Property(e => e.AntigoCombatenteStamp)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("antigoCombatenteStamp");

                entity.Property(e => e.DescricaoPartcipCombGuerrilha)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("descricaoPartcipCombGuerrilha");

                entity.HasOne(d => d.AntigoCombatenteStampNavigation)
                    .WithMany(p => p.ParticipCombateGuerrilhas)
                    .HasForeignKey(d => d.AntigoCombatenteStamp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("ParticipCombateGuerrilha_AntigoCombatente_fk");
            });

            modelBuilder.Entity<Patent>(entity =>
            {
                entity.HasKey(e => e.Patenchave);

                entity.ToTable("patent");

                entity.Property(e => e.Patenchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("patenchave");

                entity.Property(e => e.Codpatent)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codpatent");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");
            });

            

            modelBuilder.Entity<Pessoa>(entity =>
            {
                entity.HasKey(e => e.ChavePessoa)
                    .HasName("chavePessoa");

                entity.ToTable("Pessoa");

                entity.Property(e => e.ChavePessoa)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("chavePessoa")
                    .IsFixedLength(true);

                entity.Property(e => e.CodigoPessoa)
                    .HasColumnType("decimal(5, 0)")
                    .HasColumnName("codigoPessoa");

                entity.Property(e => e.Idade).HasColumnName("idade");

                entity.Property(e => e.NomePessoa)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nomePessoa")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.Property(e => e.Sexo)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("sexo")
                    .IsFixedLength(true);
            });

            modelBuilder.Entity<Pic>(entity =>
            {
                entity.HasKey(e => e.Picschave);

                entity.ToTable("pics");

                entity.Property(e => e.Picschave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("picschave");

                entity.Property(e => e.Centro).HasColumnName("centro");

                entity.Property(e => e.Codpics)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("codpics");

                entity.Property(e => e.Codprdist)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprdist");

                entity.Property(e => e.Codprlocalid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprlocalid");

                entity.Property(e => e.Codprpadm)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprpadm");

                entity.Property(e => e.Codprprov)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprprov");

                entity.Property(e => e.Cprm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cprm");

                entity.Property(e => e.Datapres)
                    .HasColumnType("datetime")
                    .HasColumnName("datapres")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Especialdad)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("especialdad")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Mancchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mancchave");

                entity.Property(e => e.Nim).HasColumnName("nim");

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nome");

                entity.Property(e => e.PassouPcs).HasColumnName("passouPcs");

                entity.Property(e => e.Prdist)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prdist")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Prlocalid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prlocalid")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Prpadm)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prpadm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Prprov)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prprov")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.Property(e => e.TipoConvocacao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("tipoConvocacao")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.MancchaveNavigation)
                    .WithMany(p => p.Pics)
                    .HasForeignKey(d => d.Mancchave)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_pics_mancebo");
            });

            modelBuilder.Entity<Prov>(entity =>
            {
                entity.HasKey(e => e.Provchave);

                entity.ToTable("prov");

                entity.Property(e => e.Provchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("provchave");

                entity.Property(e => e.Codprov)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codprov");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Paiseschave)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("paiseschave")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);
            });

            modelBuilder.Entity<Prova>(entity =>
            {
                entity.HasKey(e => e.ProvaChave)
                    .HasName("ProvaChave_Pk");

                entity.ToTable("Prova");

                entity.Property(e => e.ProvaChave)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Caminho)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("caminho");

                entity.Property(e => e.Documento).HasColumnName("documento");

                entity.Property(e => e.Picschave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("picschave");

                entity.HasOne(d => d.PicschaveNavigation)
                    .WithMany(p => p.Provas)
                    .HasForeignKey(d => d.Picschave)
                    .HasConstraintName("Prova_pics_Fk");
            });

            modelBuilder.Entity<ProvaExamesMedico>(entity =>
            {
                entity.HasKey(e => e.ProvaExamesMedicoschave)
                    .HasName("provaExamesMedicoschave_Pk");

                entity.Property(e => e.ProvaExamesMedicoschave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("provaExamesMedicoschave");

                entity.Property(e => e.Caminho)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("caminho");

                entity.Property(e => e.Documento).HasColumnName("documento");

                entity.Property(e => e.Picschave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("picschave");

                entity.Property(e => e.Qadata)
                    .HasColumnType("datetime")
                    .HasColumnName("qadata");

                entity.Property(e => e.Qcdata)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdata");

                entity.HasOne(d => d.PicschaveNavigation)
                    .WithMany(p => p.ProvaExamesMedicos)
                    .HasForeignKey(d => d.Picschave)
                    .HasConstraintName("ProvaExamesMedicos_pics_Fk");
            });

            modelBuilder.Entity<ProvaOrientaco>(entity =>
            {
                entity.HasKey(e => e.ProvaOrientacoeschave)
                    .HasName("ProvaOrientacoeschave_Pk");

                entity.Property(e => e.ProvaOrientacoeschave)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Caminho)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("caminho");

                entity.Property(e => e.Documento).HasColumnName("documento");

                entity.Property(e => e.Picschave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("picschave");

                entity.Property(e => e.Qadata)
                    .HasColumnType("datetime")
                    .HasColumnName("qadata");

                entity.Property(e => e.Qcdata)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdata");

                entity.HasOne(d => d.PicschaveNavigation)
                    .WithMany(p => p.ProvaOrientacos)
                    .HasForeignKey(d => d.Picschave)
                    .HasConstraintName("ProvaOrientacoes_pics_Fk");
            });

            modelBuilder.Entity<Psicot>(entity =>
            {
                entity.HasKey(e => e.Psicotchave);

                entity.ToTable("psicot");

                entity.Property(e => e.Psicotchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("psicotchave");

                entity.Property(e => e.Aritm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("aritm");

                entity.Property(e => e.Calig)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("calig");

                entity.Property(e => e.Codpsic)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("codpsic");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DataReal)
                    .HasColumnType("datetime")
                    .HasColumnName("dataReal");

                entity.Property(e => e.DistRealizacao)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("distRealizacao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Dit)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("dit");

                entity.Property(e => e.NomeControlador)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("nomeControlador")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Picschave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("picschave");

                entity.Property(e => e.Prenpsic)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prenpsic");

                entity.Property(e => e.ProvRealizacao)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("provRealizacao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Sinc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("sinc");

                entity.HasOne(d => d.PicschaveNavigation)
                    .WithMany(p => p.Psicots)
                    .HasForeignKey(d => d.Picschave)
                    .HasConstraintName("FK_psicot_pics");
            });

            modelBuilder.Entity<Recen>(entity =>
            {
                entity.HasKey(e => e.Recenchave)
                    .HasName("PK__Recen__4C6A6EED8F1C59D6");

                entity.ToTable("Recen");

                entity.Property(e => e.Recenchave)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.ActivarDesactivar).HasColumnName("activarDesactivar");

                entity.Property(e => e.Codmdist)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("codmdist");

                entity.Property(e => e.Codmpad)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("codmpad");

                entity.Property(e => e.Codmprov)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("codmprov");

                entity.Property(e => e.Codnivel)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("codnivel");

                entity.Property(e => e.Codnprov)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("codnprov");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Datanasc)
                    .HasColumnType("datetime")
                    .HasColumnName("datanasc")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Documento)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("documento")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Funcao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("funcao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Militar).HasColumnName("militar");

                entity.Property(e => e.Morada)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("morada")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Mordist)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("mordist")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Morlocalidade)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("morlocalidade")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Morpad)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("morpad")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Morprov)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("morprov")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Nascprov)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("nascprov")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Nivel)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("nivel")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.No)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("no");

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("nome")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Nuit)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("nuit")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Numdoc)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("numdoc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Patente)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("patente")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Sexo)
                    .IsRequired()
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("sexo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Telef)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("telef")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Tipo)
                    .IsRequired()
                    .HasColumnName("tipo")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<RecenFrequencia>(entity =>
            {
                entity.HasKey(e => e.RecenFrequenciaStamp)
                    .HasName("RecenFrequenciaStamp_pk");

                entity.Property(e => e.RecenFrequenciaStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Ano)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Documento)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("documento")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("nome")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Numdoc)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("numdoc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Recenchave)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Recenl>(entity =>
            {
                entity.HasKey(e => e.Recenlchave)
                    .HasName("PK__Recenl__40652C74BDB65862");

                entity.ToTable("Recenl");

                entity.Property(e => e.Recenlchave)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Contrato)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("contrato");

                entity.Property(e => e.Datassin)
                    .HasColumnType("datetime")
                    .HasColumnName("datassin");

                entity.Property(e => e.Local)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("local");

                entity.Property(e => e.Recenchave)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.HasOne(d => d.RecenchaveNavigation)
                    .WithMany(p => p.Recenls)
                    .HasForeignKey(d => d.Recenchave)
                    .HasConstraintName("FK__Recenl__Recencha__6CA31EA0");
            });

            modelBuilder.Entity<Reciclagem>(entity =>
            {
                entity.HasKey(e => e.ReciclagemStamp)
                    .HasName("Reciclagem_pk");

                entity.ToTable("Reciclagem");

                entity.Property(e => e.ReciclagemStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("reciclagemStamp");

                entity.Property(e => e.Ano)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ano");

                entity.Property(e => e.AntigoCombatenteStamp)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("antigoCombatenteStamp");

                entity.Property(e => e.CargoMilitar)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("cargoMilitar");

                entity.Property(e => e.NrEspecialidadeMilitar)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("nrEspecialidadeMilitar");

                entity.Property(e => e.UnidadeMilitar)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false)
                    .HasColumnName("unidadeMilitar");

                entity.HasOne(d => d.AntigoCombatenteStampNavigation)
                    .WithMany(p => p.Reciclagems)
                    .HasForeignKey(d => d.AntigoCombatenteStamp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("Reciclagem_AntigoCombatente_fk");
            });

            modelBuilder.Entity<Regime>(entity =>
            {
                entity.HasKey(e => e.Regimechave);

                entity.ToTable("regime");

                entity.Property(e => e.Regimechave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("regimechave")
                    .IsFixedLength(true);

                entity.Property(e => e.Codigo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("codigo");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao")
                    .IsFixedLength(true);
            });

            modelBuilder.Entity<Reservterrit>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("reservterrit");

                entity.Property(e => e.Codcprm)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codcprm");

                entity.Property(e => e.Patent)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("patent");

                entity.Property(e => e.Prov)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("prov");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.Property(e => e.Unid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("unid");
            });

            modelBuilder.Entity<Rol>(entity =>
            {
                entity.HasKey(e => e.RolStamp)
                    .HasName("PK__Rol__3C872F76F59DB30D");

                entity.ToTable("Rol");

                entity.Property(e => e.RolStamp).HasColumnName("RolStamp");

                entity.Property(e => e.DataRegisto)
                    .HasColumnType("datetime")
                    .HasColumnName("dataRegisto")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Nome)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("nome");
            });

            modelBuilder.Entity<Relatorio>(entity =>
            {
                entity.HasKey(e => e.RelatorioStamp);

                entity.ToTable("relatorio");

                entity.Property(e => e.RelatorioStamp)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("relatorioStamp");

                entity.Property(e => e.Edital)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false)
                    .HasColumnName("edital");
            });


            modelBuilder.Entity<Sexo>(entity =>
            {
                entity.HasKey(e => e.Codigo)
                    .HasName("codigoDescricao");

                entity.ToTable("Sexo");

                entity.Property(e => e.Codigo)
                    .HasColumnType("decimal(5, 0)")
                    .HasColumnName("codigo");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .IsFixedLength(true);
            });

            modelBuilder.Entity<Sit>(entity =>
            {
                entity.HasKey(e => e.Sitchave);

                entity.ToTable("sit");

                entity.Property(e => e.Sitchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("sitchave")
                    .IsFixedLength(true);

                entity.Property(e => e.Codsit)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("codsit");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(160)
                    .IsUnicode(false)
                    .HasColumnName("descricao")
                    .IsFixedLength(true);

                entity.Property(e => e.Tabela)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("tabela");
            });

            modelBuilder.Entity<Sitl>(entity =>
            {
                entity.HasKey(e => e.Sitlchave)
                    .HasName("PK_stil");

                entity.ToTable("sitl");

                entity.Property(e => e.Sitlchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("sitlchave")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Sitchave)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("sitchave")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.HasOne(d => d.SitchaveNavigation)
                    .WithMany(p => p.Sitls)
                    .HasForeignKey(d => d.Sitchave)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("Fk_sitl");
            });

            modelBuilder.Entity<Telefone>(entity =>
            {
                entity.HasKey(e => e.Telefonechave)
                    .HasName("Telefone_Pk");

                entity.ToTable("Telefone");

                entity.Property(e => e.Telefonechave)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("telefonechave");

                entity.Property(e => e.Numerotelefone)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("numerotelefone");

                entity.Property(e => e.Userchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userchave");

                entity.HasOne(d => d.UserchaveNavigation)
                    .WithMany(p => p.Telefones)
                    .HasForeignKey(d => d.Userchave)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("Telefone_Usuar");
            });


            modelBuilder.Entity<Teste>(entity =>
            {
                entity.HasKey(e => e.Cursochave)
                    .HasName("cursochave");

                entity.ToTable("Teste");

                entity.Property(e => e.Cursochave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("cursochave")
                    .IsFixedLength(true);

                entity.Property(e => e.Codigo)
                    .HasColumnType("decimal(5, 0)")
                    .HasColumnName("codigo");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);
            });

            modelBuilder.Entity<TesteComChave>(entity =>
            {
                entity.HasKey(e => e.TesteChave);

                entity.ToTable("TesteComChave");

                entity.Property(e => e.TesteChave).HasMaxLength(50);

                entity.Property(e => e.DataTeste).HasMaxLength(200);

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<TesteSemChave>(entity =>
            {
                entity.HasKey(e => e.TesteChave);

                entity.ToTable("TesteSemChave");

                entity.Property(e => e.TesteChave).HasMaxLength(50);

                entity.Property(e => e.DataTeste).HasMaxLength(200);

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Testm>(entity =>
            {
                entity.HasKey(e => e.Testmchave);

                entity.ToTable("testm");

                entity.Property(e => e.Testmchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("testmchave");

                entity.Property(e => e.Codtestm)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codtestm");

                entity.Property(e => e.Dataemis)
                    .HasColumnType("datetime")
                    .HasColumnName("dataemis");

                entity.Property(e => e.Datavalid)
                    .HasColumnType("datetime")
                    .HasColumnName("datavalid");

                entity.Property(e => e.Localemis)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("localemis");

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nome");

                entity.Property(e => e.Numdoc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("numdoc");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.Property(e => e.Tipodoc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("tipodoc");
            });

            modelBuilder.Entity<TipoGraficoSituacao>(entity =>
            {
                entity.HasKey(e => e.TipoGraficoSituacaoStamp)
                    .HasName("TipoGraficoSituacao_pk");

                entity.ToTable("TipoGraficoSituacao");

                entity.Property(e => e.TipoGraficoSituacaoStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("tipoGraficoSituacaoStamp");

                entity.Property(e => e.CodTipoGraficoSituacao)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codTipoGraficoSituacao");

                entity.Property(e => e.ConfiguracaoMapaSituacaoStamp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("configuracaoMapaSituacaoStamp");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TipoSituacao)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("tipoSituacao")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.ConfiguracaoMapaSituacaoStampNavigation)
                    .WithMany(p => p.TipoGraficoSituacaos)
                    .HasForeignKey(d => d.ConfiguracaoMapaSituacaoStamp)
                    .HasConstraintName("TipoGraficoSituacao_ConfiguracaoMapaSituacao_fk");
            });

            modelBuilder.Entity<Tipodoc>(entity =>
            {
                entity.HasKey(e => e.Codtipdoc);

                entity.ToTable("tipodoc");

                entity.Property(e => e.Codtipdoc)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codtipdoc");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("descricao");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");
            });

            modelBuilder.Entity<Unidade>(entity =>
            {
                entity.HasKey(e => e.Unidchave);

                entity.ToTable("unidade");

                entity.Property(e => e.Unidchave)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("unidchave")
                    .IsFixedLength(true);

                entity.Property(e => e.Codunid)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("codunid");

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Tipo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("tipo");
            });

            modelBuilder.Entity<UnidadeOrgao>(entity =>
            {
                entity.HasKey(e => e.UnidadeOrgaoStamp)
                    .HasName("UnidadeOrgao_Pk");

                entity.ToTable("UnidadeOrgao");

                entity.Property(e => e.UnidadeOrgaoStamp)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("unidadeOrgaoStamp")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Cibm)
                    .IsRequired()
                    .HasColumnName("cibm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CodUnidadeOrgao)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codUnidadeOrgao");

                entity.Property(e => e.EstabelecimentEnsino)
                    .IsRequired()
                    .HasColumnName("estabelecimentEnsino")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OrgaoStamp)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("orgaoStamp");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UnidadeDescricao)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("unidadeDescricao")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.OrgaoStampNavigation)
                    .WithMany(p => p.UnidadeOrgaos)
                    .HasForeignKey(d => d.OrgaoStamp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("UnidadeOrgao_Orgao_fk");
            });


            modelBuilder.Entity<UserFoto>(entity =>
            {
                entity.HasKey(e => e.UserFotoChave)
                    .HasName("UserFoto_pk");

                entity.ToTable("UserFoto");

                entity.Property(e => e.UserFotoChave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userFotoChave");

                entity.Property(e => e.Foto)
                    .IsRequired()
                    .HasColumnName("foto");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Userchave)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userchave")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.UserchaveNavigation)
                    .WithMany(p => p.UserFotos)
                    .HasForeignKey(d => d.Userchave)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("UserFoto_Usuar_fk");
            });

           
            

            modelBuilder.Entity<Usuar>(entity =>
            {
                entity.HasKey(e => e.Userchave);

                entity.ToTable("usuar");

                entity.Property(e => e.Userchave)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("userchave");

                entity.Property(e => e.Codusar)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("codusar");

                entity.Property(e => e.Cprm)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Drm)
                    .IsRequired()
                    .HasColumnName("drm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Estaactivo).HasColumnName("estaactivo");

                entity.Property(e => e.FotoUrl)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Login)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("login")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NivelAcademico)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("nivelAcademico")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .IsUnicode(false)
                    .HasColumnName("password");

                entity.Property(e => e.Patente)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("patente")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Pcs).HasColumnName("pcs");

                entity.Property(e => e.Qadatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qadatahora");

                entity.Property(e => e.Qalterou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qalterou");

                entity.Property(e => e.Qcdatahora)
                    .HasColumnType("datetime")
                    .HasColumnName("qcdatahora");

                entity.Property(e => e.Qcriou)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("qcriou");

                entity.Property(e => e.SelAntigoSistema)
                    .IsRequired()
                    .HasColumnName("selAntigoSistema")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelCombatente)
                    .IsRequired()
                    .HasColumnName("selCombatente")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelConfRelatorio).HasColumnName("selConfRelatorio");

                entity.Property(e => e.SelControlIncorporacao)
                    .IsRequired()
                    .HasColumnName("selControlIncorporacao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelControlUser).HasColumnName("selControlUser");

                entity.Property(e => e.SelControlarUtilizadorFirmPcs)
                    .IsRequired()
                    .HasColumnName("selControlarUtilizadorFirmPcs")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelConvocadosParaPcs)
                    .IsRequired()
                    .HasColumnName("selConvocadosParaPCS")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelDesmobiliza).HasColumnName("selDesmobiliza");

                entity.Property(e => e.SelDesmobpMan).HasColumnName("selDesmobpMan");

                entity.Property(e => e.SelDirectorA)
                    .IsRequired()
                    .HasColumnName("selDirector_a")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelEnviarSms)
                    .IsRequired()
                    .HasColumnName("selEnviarSms")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelFrecenseador).HasColumnName("selFRecenseador");

                entity.Property(e => e.SelFrecenseamento).HasColumnName("selFRecenseamento");

                entity.Property(e => e.SelIncorpMan).HasColumnName("selIncorpMan");

                entity.Property(e => e.SelIncorporacao)
                    .IsRequired()
                    .HasColumnName("selIncorporacao")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelLocalizacaoCprm)
                    .IsRequired()
                    .HasColumnName("selLocalizacaoCprm")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelMarcarCompilidoRefratario)
                    .IsRequired()
                    .HasColumnName("selMarcarCompilidoRefratario")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelMensagemEnvioSms)
                    .IsRequired()
                    .HasColumnName("selMensagemEnvioSMS")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SelMilitar).HasColumnName("selMilitar");

                entity.Property(e => e.SelPriEntrada).HasColumnName("selPriEntrada");

                entity.Property(e => e.SelRdeclaracao).HasColumnName("selRDeclaracao");

                entity.Property(e => e.SelRdiversos).HasColumnName("selRDiversos");

                entity.Property(e => e.SelRecenProvincia).HasColumnName("selRecenProvincia");

                entity.Property(e => e.SelRecrutamento).HasColumnName("selRecrutamento");

                entity.Property(e => e.SelTecnicoCprm).HasColumnName("selTecnicoCprm");

                entity.Property(e => e.SelUtSistema).HasColumnName("selUtSistema");

                entity.Property(e => e.Seladmin).HasColumnName("seladmin");

                entity.Property(e => e.Seldesmob).HasColumnName("seldesmob");

                entity.Property(e => e.SelectCadastro).HasColumnName("selectCadastro");

                entity.Property(e => e.SelectControlarManceboProvincia).HasColumnName("selectControlarManceboProvincia");

                entity.Property(e => e.SelectControlarUtilizadorSistema).HasColumnName("selectControlarUtilizadorSistema");

                entity.Property(e => e.SelectDelegado).HasColumnName("selectDelegado");

                entity.Property(e => e.SelectDeveloper).HasColumnName("selectDeveloper");

                entity.Property(e => e.SelectRecrutamento).HasColumnName("selectRecrutamento");

                entity.Property(e => e.Selincorp).HasColumnName("selincorp");

                entity.Property(e => e.Selpais).HasColumnName("selpais");

                entity.Property(e => e.Selpcs).HasColumnName("selpcs");

                entity.Property(e => e.Selprogramas).HasColumnName("selprogramas");

                entity.Property(e => e.Selrelat).HasColumnName("selrelat");

                entity.Property(e => e.Seltabelas).HasColumnName("seltabelas");

                entity.Property(e => e.Sexo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("sexo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Sitadiam).HasColumnName("sitadiam");

                entity.Property(e => e.SuperUtilizador)
                    .IsRequired()
                    .HasColumnName("superUtilizador")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Transf).HasColumnName("transf");

                entity.Property(e => e.Uniselincorp).HasColumnName("uniselincorp");

                entity.Property(e => e.Uniselpcs).HasColumnName("uniselpcs");

                entity.Property(e => e.Usaadmin).HasColumnName("usaadmin");

                entity.Property(e => e.UserChefeRepart)
                    .IsRequired()
                    .HasColumnName("userChefeRepart")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.HasOne(d => d.IdRolNavigation)
                    .WithMany(p => p.Usuars)
                    .HasForeignKey(d => d.RolStamp)
                    .HasConstraintName("usuar_rol_fk");
            });
            

            //OnModelCreatingPartial(modelBuilder);
            
        }

        //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

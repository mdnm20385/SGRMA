using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGRMA.BLL.Servico;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.DbContext;
using SGRMA.DAL.Repository;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Utility;

namespace SGRMA.IOC
{
    public static class Dependencia
    {
        public static void InjectarDependencia(this IServiceCollection service, IConfiguration configuration)
        {
            service.AddDbContext<DbSgrmContextSql>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DbConn"), sqlOptions => sqlOptions.CommandTimeout(2000));
                
            });


            service.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            service.AddScoped<IManceboRepository, ManceboRepository>();
            service.AddScoped<IPicRepository, PicRepository>();
            service.AddTransient (typeof(IAntigoSistRepository<>), typeof(AntigoSistRepository<>));
            service.AddAutoMapper(typeof(AutoMapperProfile));
            
            service.AddScoped<IUsuarService, UsuarService>();
            service.AddScoped<IRolService, RolService>();
            service.AddScoped<IUsuarService, UsuarService>();
            service.AddScoped<IProvService, ProvService>();
            service.AddScoped<IDistritoService, DistritoService>();
            service.AddScoped<IPostoAdministrativoService, PostoAdministrativoService>();
            service.AddScoped<ILocalidService, LocalidService>();
            service.AddScoped<IDashBoardService, DashBoardService>();
            service.AddScoped<IMenuService, MenuService>();
            service.AddScoped<IControlarUtilizadorService, ControlarUtilizadorService>();
            service.AddScoped<IControlarFirmPcsIntroduzidaService, ControlarFirmPcsIntroduzidaService>();
            service.AddScoped<IAuxiliarService, AuxiliarService>(); 
            service.AddScoped<IRecenService, RecenService>();
            service.AddScoped<IManceboService, ManceboService>();
            service.AddScoped<IPcsService, PcsService>();

            service.AddScoped<ISitService, SitService>();
            service.AddScoped<IPaisService, PaisService>();
            service.AddScoped<IOrgaoService, OrgaoService>();
            service.AddScoped<INivelService, NivelService>();
            service.AddScoped<ICursoService, CursoService>();
            service.AddScoped<IUnidadeService, UnidadeService>();
            service.AddScoped<IRegimeService, RegimeService>();
            service.AddScoped<IDocService, DocService>();
            service.AddScoped<IEspecialidadeService, EspecialidadeService>();
            service.AddScoped<IConfiguracaoMapaSituacaoService, ConfiguracaoMapaSituacaoService>();
            service.AddScoped<ITipoGraficoSituacaoService, TipoGraficoSituacaoService>();
            service.AddScoped<IControloUserFormularioService, ControloUserFormularioService>();
            service.AddScoped<ICprmService, CprmService>();
            service.AddScoped<IMensagemSmsService, MensagemSmsService>();
            service.AddScoped<IDispositivoInformaticoService, DispositivoInformaticoService>();
            service.AddScoped<IImenuService, ImenuService>();
            service.AddScoped<IImenuItemService, ImenuItemService>();
            service.AddScoped<IUnidadeOrgaoService, UnidadeOrgaoService>();
            service.AddScoped<IEmailService, EmailService>();
            service.AddScoped<IReportService, ReportService>();
            service.AddScoped<IRelatorioService, RelatorioService>();
            service.AddScoped<IDeclaracaoService, DeclaracaoService>();
            service.AddScoped<IAntigoSistemaService, AntigoSistemaService>();
            service.AddScoped<ITokenService, TokenService>(); 
            service.AddScoped<IImenuItemRolService, ImenuItemRolService>(); 
            service.AddScoped<IMenuRolService, MenuRolService>();
            service.AddScoped<IComputerInfoService, ComputerInfoService>();
            service.AddScoped<IControloUserSistemaService, ControloUserSistemaService>();
        }
    }
}

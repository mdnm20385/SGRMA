using System;
using System.Globalization;
using AutoMapper;
using SGRMA.DTO;
using SGRMA.Model;
using SGRMA.Model.AntigoSistema;

namespace SGRMA.Utility
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            #region Rol

            CreateMap<Rol, RolDto>().ReverseMap();

            #endregion

            #region Menu

            #endregion

            #region Usuar
            CreateMap<Usuar, UsuarDto>()
                .ForMember(destino => destino.RolDescricao
                , opt => opt.MapFrom(
                     origen => origen.IdRolNavigation.Nome))
                .ForMember(destino => destino.Estaactivo
                    , opt => opt.MapFrom(
                        origen => origen.Estaactivo == true ? 1 : 0));

            CreateMap<UsuarDto, Usuar>()
                .ForMember(destino => destino.IdRolNavigation
                    , opt => opt.Ignore())
                .ForMember(destino => destino.Estaactivo,
                    opt => opt.MapFrom(
                        origin => origin.Estaactivo == true ? true : false));
            

            #endregion

            #region Session

            CreateMap<Usuar, SessionDto>()
                .ForMember(destino => destino.RolDescricao
                    , opt => opt.MapFrom(
                        origen => origen.IdRolNavigation));
            #endregion

            #region Mancebo

            //CreateMap<Mancebo, ManceboDto>()
            //    .ForMember(destino => destino.Peso
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Peso.ToString()))))
            //    .ForMember(destino => destino.Filhos
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Filhos.ToString()))))

            //    .ForMember(destino => destino.Idadincorp
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Idadincorp.ToString()))))
            //    .ForMember(destino => destino.Encfamil
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Encfamil.ToString()))))
            //    .ForMember(destino => destino.Obsidade
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Obsidade.ToString()))));

            CreateMap<Mancebo, ManceboDto>().ReverseMap();

            #endregion

            #region Pic

            CreateMap<Pic, PicDto>().ReverseMap();

            #endregion

            #region Controlo

            CreateMap<Controlo, ControloDto>().ReverseMap();
            #endregion

            #region Prov
            CreateMap<Prov, ProvDto>().ReverseMap();
            #endregion
            #region Distrito
            CreateMap<Dist, DistritoDto>().ReverseMap();
            #endregion
            #region Posto Administrativo
            CreateMap<Pad, PadDto>().ForMember(dest => dest.Pad, opt => opt.MapFrom(src => src.Pad1))
                .ReverseMap()
                .ForMember(dest => dest.Pad1, opt => opt.MapFrom(src => src.Pad)); ;
            #endregion
            #region Localidade
            CreateMap<Localid, LocalidDto>().ReverseMap();
            #endregion
            #region Auxiliar
            CreateMap<Auxiliar, AuxiliarDto>().ReverseMap();
            #endregion
            #region Recen
            CreateMap<Recen, RecenDto>().ReverseMap();
            #endregion
            #region Sit
            CreateMap<Sit, SitDto>().ReverseMap();
            #endregion
            #region Paises
            CreateMap<Paise, PaisesDto>().ReverseMap();
            #endregion
            #region Orgao


            //    .ForMember(destino => destino.Filhos
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Filhos.ToString()))))

            //    .ForMember(destino => destino.Idadincorp
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Idadincorp.ToString()))))
            //    .ForMember(destino => destino.Encfamil
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Encfamil.ToString()))))
            //    .ForMember(destino => destino.Obsidade
            //        , opt => opt.MapFrom(
            //            origen => Convert.ToDecimal(ConverterDecimal(origen.Obsidade.ToString()))));


            //CreateMap<Orgao, OrgaoDto>()
            //    .ForMember(destino => destino.Qcdatahora
            //        , opt => opt.MapFrom(
            //            origen => origen.Qcdatahora.ToString(CultureInfo.InvariantCulture)))
            //    .ForMember(destino => destino.Qadatahora
            //        , opt => opt.MapFrom(
            //            origen => origen.Qadatahora.ToString(CultureInfo.InvariantCulture)));

            //CreateMap<OrgaoDto, Orgao>()
            //    .ForMember(destino => destino.Qcdatahora
            //        , opt => opt.MapFrom(
            //            origen => origen.Qcdatahora.ToString()))
            //    .ForMember(destino => destino.Qadatahora
            //        , opt => opt.MapFrom(
            //            origen => origen.Qadatahora.ToString()));
            CreateMap<Orgao, OrgaoDto>().ReverseMap();
            #endregion
            #region Nivel

            //CreateMap<Nivel, NivelDto>().ReverseMap();
            //CreateMap<Nivel, NivelDto>()
            //    .ForMember(d => d.Qcdatahora, opt => opt.MapFrom(x => x.Qcdatahora.ToString(CultureInfo.InvariantCulture)))
            //    .ForMember(d => d.Qadatahora, opt => opt.MapFrom(x => x.Qcdatahora.ToString(CultureInfo.InvariantCulture)));

            //CreateMap<NivelDto, Nivel>()
            //    .ForMember(d => d.Qcdatahora, opt => opt.MapFrom(x => DateTime.ParseExact(x.Qcdatahora, "yyyy-dd-MM", new CultureInfo("en-US"))))
            //    .ForMember(d => d.Qadatahora, opt => opt.MapFrom(x => DateTime.ParseExact(x.Qadatahora, "yyyy-dd-MM", new CultureInfo("en-US"))));

            CreateMap<Nivel, NivelDto>().ReverseMap();
            #endregion
            #region Curso
            CreateMap<Curso, CursoDto>().ReverseMap();
            #endregion
            #region Unidade
            CreateMap<Unidade, UnidadeDto>().ReverseMap();
            #endregion
            #region Regime
            CreateMap<Regime, RegimeDto>().ReverseMap();
            #endregion
            #region Doc
            CreateMap<Doc, DocDto>().ReverseMap();
            #endregion
            #region Especialidade
            CreateMap<Especialidade, EspecialidadeDto>().ReverseMap();
            #endregion
            #region Configuracao Mapa Situacao
            CreateMap<ConfiguracaoMapaSituacao, ConfiguracaoMapaSituacaoDto>().ReverseMap();
            #endregion
            #region Tipo Grafico Situacao
            CreateMap<TipoGraficoSituacao, TipoGraficoSituacaoDto>().ReverseMap();
            #endregion
            #region Controlo User Formulario
            CreateMap<ControloUserFormulario, ControloUserFormularioDto>().ReverseMap();
            #endregion

            #region Cprm
            CreateMap<Cprm, CprmDto>().ReverseMap();
            #endregion

            #region Dispositivo Informatico

            CreateMap<DispositivoInformatico, DispositivoInformaticoDto>().ReverseMap();
            #endregion

            #region Imenu

            CreateMap<Imenu, ImenuDto>().ReverseMap();
            #endregion
            #region ImenuItem

            CreateMap<ImenuItem, ImenuItemDto>().ReverseMap();
            #endregion

            #region Unidade Orgao
            CreateMap<UnidadeOrgao, UnidadeOrgaoDto>()
                .ForMember(destino => destino.Qcdatahora
                    , opt => opt.MapFrom(
                        origen => origen.Qcdatahora.ToString(CultureInfo.InvariantCulture)))
                .ForMember(destino => destino.Qadatahora
                    , opt => opt.MapFrom(
                        origen => origen.Qadatahora.ToString(CultureInfo.InvariantCulture)));

            CreateMap<UnidadeOrgaoDto, UnidadeOrgao>()
                .ForMember(destino => destino.Qcdatahora
                    , opt => opt.MapFrom(
                        origen => origen.Qcdatahora.ToString()))
                .ForMember(destino => destino.Qadatahora
                    , opt => opt.MapFrom(
                        origen => origen.Qadatahora.ToString()));
            #endregion

            #region MensagemSms

            CreateMap<MensagemSms, MensagemSmsDto>().ReverseMap();
            #endregion

            #region Contrato

            CreateMap<Contrato, ContratoDto>().ReverseMap();
            CreateMap<Mancebo, PcsManceboDto>()
                .ForMember(dest => dest.Picschave, opt => opt.MapFrom(src => 0)).ReverseMap();
            CreateMap<Psicot, PsicotDto>().ReverseMap();
            CreateMap<ExmeMedicAux, ExmeMedicAuxDto>().ReverseMap();
            CreateMap<Orient, OrientDto>().ReverseMap();
            CreateMap<Junta, JuntaDto>().ReverseMap();
            CreateMap<Sitl, SitlDto>().ReverseMap();
            CreateMap<Relatorio, RelatorioDto>().ReverseMap();
            CreateMap<Declaracao, DeclaracaoDto>().ReverseMap();
            CreateMap<Cadastro, CadastroDto>().ReverseMap();
            CreateMap<Provincia, ProvinciaDto>().ReverseMap();
            CreateMap<Mancdoc, MancdocDto>().ReverseMap();
            CreateMap<Formac, FormacDto>().ReverseMap();
            CreateMap<Manclingua, ManclinguaDto>().ReverseMap();
            CreateMap<ConheTecnico, ConheTecnicoDto>().ReverseMap();
            CreateMap<ConheDesportivo, ConheDesportivoDto>().ReverseMap();
            CreateMap<Mancfam, MancfamDto>().ReverseMap();
            CreateMap<Telefone, TelefoneDto>().ReverseMap();
            CreateMap<Email, EmailDto>().ReverseMap();
            CreateMap<ImenuItemRol, ImenuItemRolDto>().ReverseMap(); 
            CreateMap<MenuRol, MenuRolDto>().ReverseMap(); 
            CreateMap<MacAddressDispositivo, MacAddressDispositivoDto>().ReverseMap();
            CreateMap<ControloUserSistema, ControloUserSistemaDto>().ReverseMap();

            #endregion

        }

        private string ConverterDecimal(string value)
        {
            var valor = string.Empty;
            if (!string.IsNullOrEmpty(value))
            {
                
                if (value.Contains("."))
                {
                    valor = value.Replace(".",",");
                }
            }
            else
            {
                valor = "0,00";
            }

            return valor;
        }

        private decimal ValorDecimal(string value)
        {
            decimal total=0;
            var temp = string.Empty;
            if (!string.IsNullOrEmpty(value))
            {

                if (value.Contains("."))
                {
                    temp = value.Replace(".", ",");
                }
            }
            else
            {
                temp = "0,00";
            }


            total = Convert.ToDecimal(temp);
            return total;
        }
    }
}

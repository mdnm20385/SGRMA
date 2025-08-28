using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IManceboService
    {
        Task<List<ManceboDto>> Lista();
        Task<List<ManceboDto>> GetSituacao();
        Task<List<ManceboDto>> GetMancebo(string nimNome);
        Task<ManceboDto> Criar(ManceboDto modelo);
        Task<bool> Editar(ManceboDto modelo);
        Task<bool> Eliminar(string id);
        Task<List<ManceboDto>> GetMancebos(string nimNome, string login, string rol);
        Task<List<ManceboDto>> ControlarFirmPcsIntroduzida(string prov, string dist, string pad, string localid, string situacao, DateTime? dataInicio, DateTime ? dataFim);

        Task<List<ManceboDto>> GetMarcarCompilidoRefratario(string prov, string tipoSituacao, DateTime? dataInicio, DateTime? dataFim);
        Task<List<ManceboDto>> MarcarCompilidoRefratarios(string prov, string tipoSituacao, DateTime? dataInicio, DateTime? dataFim);

        //Task<ManceboDto> Desmobilizacao(ManceboDto manceboDto);
        Task<List<ManceboDto>> GetRecrutaIncoporados(string nimNome, string cprm);
        Task<bool> Desmobilizacao(ManceboDto manceboDto);
        Task<string> RemoverMancdoc(string mancdocchave);
        Task<string> RemoverFormacao(string formacchave);
        Task<string> RemoverManclingua(string manclinguastamp);
        Task<string> RemoverMancfam(string mancfamchave);
        Task<string> RemoverConheTecnico(string conheTecnicochave);
        Task<string> RemoverConheDesportivo(string conheDesportivochave);
        Task<List<ManceboDto>> ConvocacaoManceboPcs(ManceboConvocacaoDto manceboConvocacao);
        Task<string> ConvocarManceboPcs(string prprov, string prdist, string prpadm, string prlocalid,string tipoconvocacao, DateTime dataApresentacao, string especialidade,string sessao, List<ManceboDto> mancebolist);
        Task<ManceboDto> GetConvocacaoDirectaPcs(string nimNome);
        Task<string> ConvocacaoDirectaManceboPcs(string tipoconvocacao, DateTime dataApresentacao, string especialidade, string sessao, ManceboDto mancebo);
        Task<List<ConvocacaoIncorpDto>> GetConvocacaoManceboIncorporacao(string prprov, string prdist, string prpadm, string prlocalid, string dataNascInicio, string dataNascFim, bool intervaloAnos, string nivelAcademico, string especialidade, string dataRealizPcsInicio, string dataRealizPcsFim, bool intervaloData);
        Task<List<PicDto>> GetConvocacaoIncorporacao(ConvocacaoIncorpDto convocacaoIncorp);
        Task<string> ConvocacaoIncorporacaoMancebo(string especialidade, string destino, string cib, string turno,string sessao, List<PicDto> picList);
        Task<ManceboDto> GetConvocacaoDirectaIncorporacao(string nimNome);
        Task<string> ConvocacaoDirectaManceboIncorp(string especialidade, string destino, string cib, string turno, string sessao, ManceboDto mancebo);
        Task<string> CancelarMancConvocadoPcs(long nim, string sessao);
        Task<string> CancelarMancConvocadoIncorp(long nim, string sessao);
        
        Task<ManceboDto> GetIncorporarMancebo(string nimNome);

        Task<string> IncorporarMancebo(string situacao, DateTime anoincorp, string centronstrucaobasica, string sessao,ManceboDto mancebo);
        Task<List<ManceboDto>> GetManceboOcorrencia(string tipoocorrencia,string dataOcorrencia);
        Task<List<ManceboDto>> GetConvocadoPcs(ManceboConvocacaoDto mancConvocacao);
        Task<List<ManceboDto>> GetControlIncorporacao(string prov, string turno, string sexo, string nivelAcademico, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos, string situacao);
        Task<List<ManceboDto>> GetManceboDeclaracao(string nimNome);
        Task<bool> CheckNumeroDocumentos(string numdoc);
        Task<ManceboDto> GetManceb(long nim);
        Task<List<List<ManceboPcs>>> RelatorioListaMancebosProntoClassificars(string cprm, string sexo, string dataRecencInicio, string dataRecenFim, bool intervaloAnos);
        Task<List<List<ManceboPcs>>> EditalPcsPorDistrito(string prov, string dist, string postoadmin, string localid, string sexo, string dataApresInicio, string dataApresFim, bool intervaloAnos);
        Task<List<List<ManceboPcs>>> EditalPcsProvincias(string prov, string sexo, string dataApresInicio, string dataApresFim, bool intervaloAnos);
        Task<List<List<ManceboPcs>>> RelatorioListaMancebosProntoIncorporars(string cprm, string sexo, string dataRecencInicio, string dataRecenFim, bool intervaloAnos);
        Task<List<List<ManceboPcs>>> EditalIncorporacaoPorDistritos(string cprm, string dist, string postoadmin, string localid, string sexo, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos, string turno, string nivelAcademico, string destino);
        Task<List<List<ManceboPcs>>> EditalIncorporacaoPorProvincias(string cprm, string sexo, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos, string turno, string nivelAcademico, string destino);
        Task<List<List<ManceboPcs>>> EstatisticaIncorporacaoPorEspecialidade(string cprm, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos);
        Task<List<List<ManceboPcs>>> RelatorioListaMancebosInaptos(string cprm, string sexo, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos);
        Task<List<ProvinciaDto>> GetMapaGraficos(string situacao, string tipoGraf, string dataInicio, string dataFim);
        Task<List<ManceboDto>> GetDesmobilizados(string prov, string dist, string postoadmin, string localid, string orgao, string unidadeOrgao, string dataDesmInicio, string dataDesmFim, bool intervaloAnos);
    }
}

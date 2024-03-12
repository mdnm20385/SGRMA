using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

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
        Task<PaginationResponse<List<ManceboDto>>> GetMancebos(string nimNome, int currentNumber, int pagesize);
        Task<PaginationResponse<List<ManceboDto>>> ControlarFirmPcsIntroduzida(string prov, string dist, string pad, string localid, string situacao, DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize);

        Task<PaginationResponse<List<ManceboDto>>> GetMarcarCompilidoRefratario(string prov, string tipoSituacao, DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize);
        Task<List<ManceboDto>> MarcarCompilidoRefratarios(string prov, string tipoSituacao, DateTime dataInicio, DateTime dataFim);

        //Task<ManceboDto> Desmobilizacao(ManceboDto manceboDto);
        Task<PaginationResponse<List<ManceboDto>>> GetRecrutaIncoporados(string nimNome, int currentNumber, int pagesize);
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
        Task<List<ConvocacaoIncorpDto>> GetConvocacaoManceboIncorporacao(string prprov, string prdist, string prpadm, string prlocalid, DateTime dataNascInicio, DateTime dataNascFim, bool intervaloAnos, string nivelAcademico, string especialidade, DateTime dataRealizPcsInicio, DateTime dataRealizPcsFim, bool intervaloData);
        Task<List<PicDto>> GetConvocacaoIncorporacao(ConvocacaoIncorpDto convocacaoIncorp);
        Task<string> ConvocacaoIncorporacaoMancebo(string especialidade, string destino, string cib, string turno,string sessao, List<PicDto> picList);
        Task<ManceboDto> GetConvocacaoDirectaIncorporacao(string nimNome);
        Task<string> ConvocacaoDirectaManceboIncorp(string especialidade, string destino, string cib, string turno, string sessao, ManceboDto mancebo);
        Task<ManceboDto> GetIncorporarMancebo(string nimNome);

        Task<string> IncorporarMancebo(string situacao, DateTime anoincorp, string centronstrucaobasica, string sessao,ManceboDto mancebo);
        Task<List<ManceboDto>> GetManceboOcorrencia(string tipoocorrencia);
        Task<List<ManceboDto>> GetConvocadoPcs(ManceboConvocacaoDto mancConvocacao);
        Task<List<ManceboDto>> GetControlIncorporacao(string prov, string turno, string sexo, string nivelAcademico, DateTime dataIncorpInicio, DateTime dataIncorpFim, bool intervaloAnos, string situacao);
        Task<ManceboDto> GetManceboDeclaracao(string nimNome);
        Task<bool> CheckNumeroDocumentos(string numdoc);
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class ControlarUtilizadorService : IControlarUtilizadorService
    {
        private readonly IGenericRepository<Controlo> _menuRepository;
        private readonly IGenericRepository<Usuar> _usuarRepository;
        private readonly IMapper _mapper;

        public ControlarUtilizadorService(IGenericRepository<Controlo> menuRepository, IMapper mapper, IGenericRepository<Usuar> usuarRepository)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
            _usuarRepository = usuarRepository;
        }
        public async Task<List<ControloDto>> GetControlo()
        {
            try
            {
                // var qry = "select distinct(obsevacao) from controlo";
                // qry += Pbl.SelectDeveloper ? " group by obsevacao" : " where  obsevacao <> 'Actualizar Mancebo' and obsevacao<>'Apagar Número do Telefone do Utilizador' and obsevacao<>'Inserir Utilizador' and obsevacao<>'Inserir Mancebo' and obsevacao<>'Apagar Mancebo' and obsevacao<>'Apagar email do Utilizador' and obsevacao<>'Alterar Utilizador' and obsevacao<>'Apuramento Individual Unica Para Exames' and obsevacao<>'Incorporar Mancebo no Centro de Instrucao Basica' and obsevacao<>'Actualizar Técnico do CPRM' and obsevacao<>'Inserir Técnico do CPRM' and obsevacao<>'Mancebo Seleccionado Para PCS' and obsevacao<>'Inserir Recenseador' and obsevacao<>'Apuramento Individual Para Exames' and obsevacao<>'Actualizar Recenseador'  group by obsevacao";
                DataTable table = new DataTable();
                table.Clear();
                table.Columns.Add("obsevacao", typeof(string));
                // Here we add five DataRows.
                table.Rows.Add("Actualizar FIRM");
                table.Rows.Add("Desmobilizado");
                table.Rows.Add("Incorporar Mancebo");
                table.Rows.Add("Inserir FIRM");
                table.Rows.Add("Inserir PCS");
                table.Rows.Add("Recruta Incorporado");
                table.Rows.Add("Refratario");


                var dt =  table;
                var controlo = new ControloDto();
                var controloList = GetObjectInstance.ConvertDataTable(dt, controlo);

                return controloList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }


        public async Task<List<ManceboDto>> GetManceboListas(string userchave, string descricaoEvento, string contador, string data)
        {
            var qCriouData = Convert.ToDateTime(data);
            var _contador = Convert.ToInt32(contador);
            var qryUser = $"select login from usuar where userchave='{userchave!.Trim()}'";
            var userDt = _usuarRepository.GetDataTable(qryUser).Result;
            var loginUser = userDt.Rows[0]["login"].ToString()!.Trim();

            var periodo = string.Empty;
            var qry = string.Empty;

            if (descricaoEvento.Trim() == "Inserir FIRM".Trim())
            {
                periodo = $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{qCriouData:yyyy/MM/dd}') and convert(datetime,'{qCriouData:yyyy/MM/dd}')";
                qry = $@"select top {_contador} *  from mancebo where lTrim(rTrim(qcriou))='{loginUser.Trim()}' and {periodo}";
            }
            else if (descricaoEvento.Trim() == "Inserir PCS".Trim())
            {
                periodo = $"convert(datetime, convert(varchar(10), p.qadatahora, 102)) between convert(datetime,'{qCriouData:yyyy/MM/dd}') and convert(datetime,'{qCriouData:yyyy/MM/dd}')";
                qry = $@"select top {_contador} * from mancebo m join pics p on m.mancchave=p.mancchave where {periodo}  and lTrim(rTrim(p.qalterou))='{loginUser}'";
            }

            var mancDt = _menuRepository.GetDataTable(qry).Result;
            var mancList = GetManceboList(mancDt);
            return mancList;
        }

        private List<ManceboDto>  GetManceboList(DataTable mancDt)
        {
            var manceboList = new List<ManceboDto>();
            foreach (DataRow dr in mancDt.Rows)
            {
                var manc = new ManceboDto();
                manc.Nim = Convert.ToInt64(dr["nim"]);
                manc.Nome = dr["nome"].ToString();
                manc.Cprm = dr["cprm"].ToString();
                manc.Bi = dr["bi"].ToString();
                manc.Talao = dr["talao"].ToString();
                manceboList.Add(manc);
            }

            return manceboList;
        }

        public async Task<List<ControloDto>> Lista(string provchave, string userchave, string controlo, bool drm, string dataInicio, string dataFim,bool intervaloAnos)
        {
            var dataIni = Convert.ToDateTime(dataInicio);
            var dataFi = Convert.ToDateTime(dataFim);
            

            var qry = $"select * from usuar where lTrim(rTrim(userchave))='{userchave.Trim()}'";
            var dt = await _menuRepository.GetDataTable(qry);
            var login = dt.Rows[0]["login"].ToString()!.Trim();
            
            var qryList = string.Empty;
            var controloDt = new DataTable();
            var periodo = string.Empty;



            if (controlo.Trim() == "Inserir FIRM".Trim())
            {
                
                periodo = intervaloAnos ? $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataIni:yyyy/MM/dd}') and convert(datetime,'{dataFi:yyyy/MM/dd}')" : $"convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{dataIni:yyyy/MM/dd}')";
                qryList = $@"select '' as obsevacao,count(qcriou) as contador,CONVERT(date,qcdatahora,103) as data  from mancebo where {periodo} and lTrim(rTrim(qcriou))='{login}' and situacao='Pronto a Classificar' group by CONVERT(date,qcdatahora,103) order by data";
                controloDt = _menuRepository.GetDataTable(qryList).Result;
            }
            else if (controlo.Trim() == "Inserir PCS".Trim())
            {
                periodo = intervaloAnos ? $"convert(datetime, convert(varchar(10), p.qadatahora, 102)) between convert(datetime,'{dataIni:yyyy/MM/dd}') and convert(datetime,'{dataFi:yyyy/MM/dd}')" : $"convert(datetime, convert(varchar(10), p.qadatahora, 102)) = convert(datetime,'{dataIni:yyyy/MM/dd}')";
                qryList = $@"select '' as obsevacao,count(p.qalterou) as contador,CONVERT(date,p.qadatahora,103) as data  from mancebo m join pics p on m.mancchave=p.mancchave where {periodo} and situacao in ('Pronto a Incorporar','Inapto','Aguarda Classificação') and lTrim(rTrim(p.qalterou))='{login}' group by CONVERT(date,p.qadatahora,103) order by data";
                controloDt = _menuRepository.GetDataTable(qryList).Result;
            }
            else
            {
                //controloDt = _menuRepository.GetDataTable(qryList).Result;
                return null;
            }
            
            var mancList = GetManceboLista(controloDt, controlo);


            return  mancList;
        }

        private List<ControloDto> GetManceboLista(DataTable controloDt,string observacao)
        {
            var controloList = new List<ControloDto>();
            foreach (DataRow dr in controloDt.Rows)
            {
                var controlo = new ControloDto();
                controlo.Obsevacao = observacao;
                controlo.Contador = Convert.ToInt32(dr["contador"]);
                controlo.Dat = Convert.ToDateTime(dr["data"]).ToString("dd/MM/yyyy");
                controloList.Add(controlo);
            }
            return controloList;
        }


        

        private List<ControloDto> GetConvertToControloDto(List<Controlo> controloData,string observacao)
        {
            var listControlo = new List<ControloDto>();

            foreach (var controlo in controloData)
            {
                var controloDto = GetControlo(controlo, observacao);
                listControlo.Add(controloDto);
            }
            return listControlo;
        }

        private ControloDto GetControlo(Controlo pais, string observacao)
        {
            var controlo = new ControloDto();
            //controlo.Obsevacao = pais.Obsevacao;
            controlo.Obsevacao = observacao;
            controlo.Contador = pais.Contador;
            controlo.Data = pais.Data;
            controlo.Dat = pais.Data.ToString("dd/MM/yyyy");
            return controlo;
        }

        private ControloDto ConvertToControloDto(Controlo controlo)
        {
            var controloDto = new ControloDto();
            controloDto.Controlochave = controlo.Controlochave;
            controloDto.Codcontrolo = controlo.Codcontrolo;
            controloDto.Login = controlo.Login;
            controloDto.Data = controlo.Data;
            controloDto.Formulario = controlo.Formulario;
            controloDto.Obsevacao = controlo.Obsevacao;
            controloDto.Userchave = controlo.Userchave;
            controloDto.Contador = controlo.Contador;
            controloDto.Dat = controlo.Dat;
            return controloDto;
        }
    }
}

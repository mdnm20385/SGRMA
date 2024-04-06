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
    public class ControloUserFormularioService: IControloUserFormularioService
    {
        private readonly IGenericRepository<ControloUserFormulario> _controloUserFormularioRepository;
        private readonly IMapper _mapper;

        public ControloUserFormularioService(IGenericRepository<ControloUserFormulario> controloUserFormularioRepository, IMapper mapper)
        {
            _controloUserFormularioRepository = controloUserFormularioRepository;
            _mapper = mapper;
        }
       


        public async Task<List<ControloUserFormularioDto>> GetControloUserFormulario(string username, string login, DateTime dataInicio, DateTime dataFim)
        {
            try
            {
                var qry = string.Empty;

                var cond = string.Empty;
                cond = cond + $" and lTrim(rTrim(qcriou)) ='{login.Trim()}'";
                var periodo = $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";

               

                qry = $@"select * from ControloUserFormulario where {periodo} {cond}
                            order by codControloUserFormulario";


                var controloUser = await _controloUserFormularioRepository.GetDataTable(qry);
                var result =await GetUserFormulario(controloUser);
                return  result;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<ControloUserFormularioDto> AddControlUserForms(string nomeUtilizador,string cprm,string login,string userchave, string inicioSessao, string fechoSessao, string abrirFormNormal, string fecharFormNormal,
            string textFormulario, string form, string text, string inicio, string fecho)
        {
            try
            {
                var horaEntrada = string.Empty;
                var formulario = string.Empty;
                var horaSaida = string.Empty;
                var codigo = await GetMaxCodigo();
                if (inicioSessao == "0")
                {
                    formulario = "Início da Sessão";
                    horaSaida = "";

                    if (DateTime.Now.Minute >= 0 && DateTime.Now.Minute <= 9)
                    {
                        horaEntrada = DateTime.Now.Hour + ":0" + DateTime.Now.Minute;
                    }
                    else
                    {
                        horaEntrada = DateTime.Now.Hour + ":" + DateTime.Now.Minute;
                    }
                
                }

                if (fechoSessao == "1")
                {
                    formulario = "Fim da Sessão";
                    horaEntrada = "";
                    horaSaida = string.Empty;

                    if (DateTime.Now.Minute >= 0 && DateTime.Now.Minute <= 9)
                    {
                        horaSaida = DateTime.Now.Hour + ":0" + DateTime.Now.Minute;
                    }
                    else
                    {
                        horaSaida = DateTime.Now.Hour + ":" + DateTime.Now.Minute;
                    }
                }

                if (abrirFormNormal == "2")
                {
                    horaEntrada = string.Empty;
                    formulario = textFormulario;
                    horaSaida = "";

                    if (DateTime.Now.Minute >= 0 && DateTime.Now.Minute <= 9)
                    {
                        horaEntrada = DateTime.Now.Hour + ":0" + DateTime.Now.Minute;
                    }
                    else
                    {
                        horaEntrada = DateTime.Now.Hour + ":" + DateTime.Now.Minute;
                    }
                
                }


                if (fecharFormNormal == "3")
                {
                    horaEntrada = "";
                    horaSaida = string.Empty;
                    formulario = textFormulario;

                    if (DateTime.Now.Minute >= 0 && DateTime.Now.Minute <= 9)
                    {
                        horaSaida = DateTime.Now.Hour + ":0" + DateTime.Now.Minute;
                    }
                    else
                    {
                        horaSaida = DateTime.Now.Hour + ":" + DateTime.Now.Minute;
                    }
                
                }
                var userFormulario=new ControloUserFormularioDto();
                userFormulario.CodControloUserFormulario = codigo;
                userFormulario.NomeUser = !string.IsNullOrEmpty(nomeUtilizador) ? nomeUtilizador : ""; 
                userFormulario.Cprm = !string.IsNullOrEmpty(cprm) ? cprm : ""; 
                userFormulario.DescricaoFormulario = !string.IsNullOrEmpty(formulario) ? formulario : ""; 
                userFormulario.NomeFormulario = !string.IsNullOrEmpty(form) ? form : ""; 
                userFormulario.TextFormulario = !string.IsNullOrEmpty(text) ? text : ""; 
                userFormulario.InicioFormulario = !string.IsNullOrEmpty(inicio) ? inicio : ""; 
                userFormulario.FechoFormulario = !string.IsNullOrEmpty(fecho) ? fecho : "";
                userFormulario.HoraEntrada = !string.IsNullOrEmpty(horaEntrada) ? horaEntrada : ""; 
                userFormulario.HoraSaida = !string.IsNullOrEmpty(horaSaida) ? horaSaida : ""; 
                userFormulario.Qcriou = !string.IsNullOrEmpty(login) ? login : ""; 
                userFormulario.Qcdatahora = DateTime.Now;
                userFormulario.ComputerName = "";
                userFormulario.ContaStatus = true;
                userFormulario.Userchave = userchave;
                var criar =await Criar(userFormulario);
                return criar;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
        

        public async Task<int> GetMaxCodigo()
        {
            int cod = await _controloUserFormularioRepository.Maxiomo("ControloUserFormulario", "codControloUserFormulario", "");
            return cod;
        }

        private async Task<List<ControloUserFormularioDto>> GetUserFormulario(DataTable table)
        {
            var userFormularioList = new List<ControloUserFormularioDto>();
            foreach (DataRow dr in table.Rows)
            {
                var userFormulario=GetUserFormularioDt(dr);
                userFormularioList.Add(userFormulario);
            }
            return userFormularioList;
        }

        private ControloUserFormularioDto GetUserFormularioDt(DataRow dr)
        {
            var controloUser = new ControloUserFormularioDto();
            controloUser.CodControloUserFormulario = !string.IsNullOrEmpty(dr["codControloUserFormulario"].ToString()) ? Convert.ToDecimal(dr["codControloUserFormulario"]) : 0; 
            controloUser.ControloUserFormularioStamp = dr["controloUserFormularioStamp"].ToString(); 
            controloUser.NomeUser = dr["nomeUser"].ToString();
            controloUser.Cprm = dr["cprm"].ToString();
            controloUser.DescricaoFormulario = dr["descricaoFormulario"].ToString();
            controloUser.NomeFormulario = dr["nomeFormulario"].ToString();
            controloUser.TextFormulario = dr["textFormulario"].ToString();
            controloUser.InicioFormulario = dr["inicioFormulario"].ToString();
            controloUser.FechoFormulario = dr["fechoFormulario"].ToString();
            controloUser.HoraEntrada = dr["horaEntrada"].ToString();
            controloUser.HoraSaida = dr["horaSaida"].ToString();
            controloUser.Qcriou = dr["qcriou"].ToString();
            controloUser.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            controloUser.QcData = Convert.ToDateTime(dr["qcdatahora"]).ToString("dd/MM/yyyy");
            controloUser.ComputerName = dr["computerName"].ToString(); 
            controloUser.ContaStatus = Convert.ToBoolean(dr["contaStatus"]);
            controloUser.Userchave = dr["userchave"].ToString();
            return controloUser;
        }

        private async Task<PaginationResponse<List<ControloUserFormularioDto>>> ConvertToPaginationControloUserDto(DAL.Repository.PaginationResponse<List<ControloUserFormulario>> controloUser)
        {
            var data = GetConvertToControloUserDto(controloUser.Data);

            var result = new PaginationResponse<List<ControloUserFormularioDto>>(controloUser.TotalCount, data, controloUser.CurrentPageNumber, controloUser.PageSize);

            return result;
        }
        
        private List<ControloUserFormularioDto> GetConvertToControloUserDto(List<ControloUserFormulario> controloUserData)
        {
            var listControlo = new List<ControloUserFormularioDto>();

            foreach (var controloUser in controloUserData)
            {
                var controloDto = GetControloUser(controloUser);
                listControlo.Add(controloDto);
            }
            return listControlo;
        }

        private ControloUserFormularioDto GetControloUser(ControloUserFormulario controlo)
        {
            var controloUser = new ControloUserFormularioDto();
            controloUser.CodControloUserFormulario = controlo.CodControloUserFormulario;
            controloUser.ControloUserFormularioStamp = controlo.ControloUserFormularioStamp;
            controloUser.NomeUser = controlo.NomeUser;
            controloUser.Cprm = controlo.Cprm;
            controloUser.DescricaoFormulario = controlo.DescricaoFormulario;
            controloUser.NomeFormulario = controlo.NomeFormulario;
            controloUser.TextFormulario = controlo.TextFormulario;
            controloUser.InicioFormulario = controlo.InicioFormulario;
            controloUser.FechoFormulario = controlo.FechoFormulario;
            controloUser.HoraEntrada = controlo.HoraEntrada;
            controloUser.HoraSaida = controlo.HoraSaida;
            controloUser.Qcriou = controlo.Qcriou;
            controloUser.Qcdatahora = controlo.Qcdatahora;
            controloUser.QcData = Convert.ToDateTime(controloUser.Qcdatahora).ToString("dd/MM/yyyy");
            controloUser.ComputerName = controlo.ComputerName;
            controloUser.ContaStatus = controlo.ContaStatus;
            controloUser.Userchave = controlo.Userchave;
            return controloUser;
        }

        public async Task<ControloUserFormularioDto> Criar(ControloUserFormularioDto modelo)
        {
            try
            {
                modelo.ControloUserFormularioStamp = Pbl.Stamp().Trim();
                var userFormularioCriado = await _controloUserFormularioRepository.Criar(_mapper.Map<ControloUserFormulario>(modelo));
                if (string.IsNullOrEmpty(userFormularioCriado.ControloUserFormularioStamp))
                {
                    throw new TaskCanceledException("Não foi possivel criar " + modelo.NomeFormulario);
                }

                var query = await _controloUserFormularioRepository.Consultar(u => u.ControloUserFormularioStamp == userFormularioCriado.ControloUserFormularioStamp);
                userFormularioCriado = query.First();

                return _mapper.Map<ControloUserFormularioDto>(userFormularioCriado);

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

    }
}

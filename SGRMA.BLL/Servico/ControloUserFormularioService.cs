using System;
using System.Collections.Generic;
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
       


        public async Task<List<ControloUserFormularioDto>> GetControloUserFormulario(string username, string login, DateTime dataInicio, DateTime dataFim, bool intervaloAnos)
        {
            try
            {
                string qry;

                var cond = string.Empty;
                cond = cond + $" and lTrim(rTrim(qcriou)) ='{login.Trim()}'";
                var periodo = string.Empty;
                periodo = intervaloAnos ? $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')" : $"convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{dataInicio:yyyy/MM/dd}')";
                var result = new List<ControloUserFormularioDto>();
                if (!string.IsNullOrEmpty(username))
                {
                    qry = $@"select * from ControloUserFormulario where {periodo} {cond}
                            order by codControloUserFormulario";
                    var controloUser = await _controloUserFormularioRepository.GetObjectList(qry);
                    result = await GetUserFormulario(controloUser);
                }

                return  result;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
        private Task<List<ControloUserFormularioDto>> GetUserFormulario(List<ControloUserFormulario> table)
        {
            var userFormularioList = _mapper.Map<List<ControloUserFormulario>, List<ControloUserFormularioDto>>(table);
            foreach (var userFormulario in userFormularioList.AsEnumerable())
            {
                userFormulario.QcData = userFormulario.Qcdatahora.ToString("dd/MM/yyyy");
            }
            return Task.FromResult(userFormularioList);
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
            var cod = await _controloUserFormularioRepository.Maxiomo("ControloUserFormulario", "codControloUserFormulario", "");
            return cod;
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

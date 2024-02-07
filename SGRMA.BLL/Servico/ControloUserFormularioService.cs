using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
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
       


        public async Task<PaginationResponse<List<ControloUserFormularioDto>>> GetControloUserFormulario(string username, string login, DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize)
        {
            try
            {
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;

                var qry = string.Empty;

                var cond = string.Empty;
                cond = cond + $" and lTrim(rTrim(qcriou)) ='{login.Trim()}'";

                //var dataIni = Convert.ToDateTime(dataInicio);
                //var dataFi = Convert.ToDateTime(dataFim);
                var periodo = $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";

               

                qry = $@"
                            select count(*) from ControloUserFormulario where {periodo} {cond}

                            select * from ControloUserFormulario where {periodo} {cond}
                            order by codControloUserFormulario 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
            

                var controloUser = await _controloUserFormularioRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = ConvertToPaginationControloUserDto(controloUser);
                return await result;
            }
            catch
            {
                throw;
            }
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

       

    }
}

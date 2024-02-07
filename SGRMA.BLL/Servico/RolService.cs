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
    public class RolService : IRolService
    {
        private readonly IGenericRepository<Rol> _rolRepository;
        private readonly IMapper _mapper;

        public RolService(IGenericRepository<Rol> rolRepository, IMapper mapper)
        {
            _rolRepository = rolRepository;
            _mapper = mapper;
        }

        public async Task<List<RolDto>> Lista()
        {
            try
            {
                var listaRoles = await _rolRepository.Consultar();
                var listaRol = listaRoles.OrderBy(x => x.Codigo);
                return _mapper.Map<List<RolDto>>(listaRol.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaginationResponse<List<RolDto>>> GetFuncao(string nome, int currentNumber, int pagesize)
        {
            try
            {
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;

                var qry = string.Empty;
                if (!string.IsNullOrEmpty(nome))
                {
                    qry = $@"
                            select count(*) from Rol where lTrim(rTrim(nome)) like '%{nome.Trim()}%'

                            select * from Rol where lTrim(rTrim(nome)) like '%{nome.Trim()}%'
                            order by codigo 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }
                else if (string.IsNullOrEmpty(nome))
                {
                    qry = $@"
                            select count(*) from Rol

                            select * from Rol Rol
                            order by codigo 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }

                var rolDto = await _rolRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = ConvertToPaginationRolDto(rolDto);
                return await result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<PaginationResponse<List<RolDto>>> ConvertToPaginationRolDto(DAL.Repository.PaginationResponse<List<Rol>> rol)
        {
            var data = GetConvertToRolDto(rol.Data);

            var result = new PaginationResponse<List<RolDto>>(rol.TotalCount, data, rol.CurrentPageNumber, rol.PageSize);

            return result;
        }

        private List<RolDto> GetConvertToRolDto(List<Rol> rolData)
        {
            var listRol = new List<RolDto>();

            foreach (var rol in rolData)
            {
                var auxiliarDto = GetRol(rol);
                listRol.Add(auxiliarDto);
            }
            return listRol;
        }

        private RolDto GetRol(Rol rol)
        {
            var rolDto = new RolDto();
            rolDto.RolStamp = rol.RolStamp;
            rolDto.Codigo = Convert.ToInt32(rol.Codigo);
            rolDto.Nome = rol.Nome;
            return rolDto;
        }

        public async Task<RolDto> Criar(RolDto modelo)
        {
            try
            {
                modelo.RolStamp = Pbl.Stamp();
                modelo.DataRegisto = DateTime.Now;

                var usuarCriado = await _rolRepository.Criar(_mapper.Map<Rol>(modelo));
                if (usuarCriado.RolStamp=="" || usuarCriado.RolStamp == null)
                {
                    throw new TaskCanceledException("Nao foi possivel criar role");
                }
                
                var query = await _rolRepository.Consultar(u => u.RolStamp == usuarCriado.RolStamp);
                usuarCriado = query.First();

                return _mapper.Map<RolDto>(usuarCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(RolDto modelo)
        {
            try
            {
                var rolModelo = _mapper.Map<Rol>(modelo);
                var rolEncontrado = await _rolRepository.Obter(u => u.RolStamp == modelo.RolStamp);
                if (rolEncontrado == null)
                {
                    throw new TaskCanceledException("Rol nao existe");
                }

                rolEncontrado.Nome = rolModelo.Nome;
                bool resposta = await _rolRepository.Editar(rolEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar role");
                return resposta;
            }
            catch (Exception e)
            {
                throw;
            }
        }
        

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var rolEncontrado = await _rolRepository.Obter(u =>
                    u.RolStamp == id);
                if (rolEncontrado == null)
                {
                    throw new TaskCanceledException("Role nao existe");
                }

                bool resposta = await _rolRepository.Eliminar(rolEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar role");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int cod = await _rolRepository.Maxiomo("Rol", "codigo", "");
            return cod;
        }

        
    }
}

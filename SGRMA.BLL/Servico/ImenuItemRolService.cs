using SGRMA.BLL.Servico.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;
using AutoMapper;
using SGRMA.DAL.Repository.Interface;

namespace SGRMA.BLL.Servico
{
    public class ImenuItemRolService: IImenuItemRolService
    {
        private readonly IGenericRepository<ImenuItemRol> _imenuItemRolRepository;
        private readonly IMapper _mapper;

        public ImenuItemRolService(IGenericRepository<ImenuItemRol> imenuItemRolDtoRepository, IMapper mapper)
        {
            _imenuItemRolRepository = imenuItemRolDtoRepository;
            _mapper = mapper;
        }
        public async Task<List<ImenuItemRolDto>> Lista()
        {
            try
            {
                var lista = await _imenuItemRolRepository.Consultar();
                return _mapper.Map<List<ImenuItemRolDto>>(lista.ToList());
            }
            catch(Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<int> GetCodigo()
        {
            int cod = await _imenuItemRolRepository.Maxiomo("IMenuItemRol", "iMenuItemRol","");
            return cod;
        }

        public async Task<ImenuItemRolDto> Criar(ImenuItemRolDto modelo)
        {
            try
            {
                int codigo = await _imenuItemRolRepository.Maxiomo("IMenuItemRol", "IMenuItemRolId", "");
                modelo.ImenuItemRolId = codigo + 1;
                var menuItemCriado = await _imenuItemRolRepository.Criar(_mapper.Map<ImenuItemRol>(modelo));
                if (menuItemCriado.ImenuItemStamp == 0)
                {
                    throw new TaskCanceledException("Não foi possivel criar menu item role");
                }


                var query = await _imenuItemRolRepository.Consultar(u => u.ImenuItemRolId == menuItemCriado.ImenuItemRolId);
                menuItemCriado = query.First();



                return _mapper.Map<ImenuItemRolDto>(menuItemCriado);

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<bool> Editar(ImenuItemRolDto modelo)
        {
            try
            {
                var imenuItemModelo = _mapper.Map<ImenuItemRol>(modelo);
                var imenuItemEncontrado = await _imenuItemRolRepository.Obter(u => u.ImenuItemRolId == modelo.ImenuItemRolId);
                if (imenuItemEncontrado == null)
                {
                    throw new TaskCanceledException("Não existe");
                }
                #region Passarem de Parametro
                imenuItemEncontrado.ImenuItemStamp = modelo.ImenuItemStamp;
                imenuItemEncontrado.RolStamp = modelo.RolStamp;
                imenuItemEncontrado.ImenuStamp = modelo.ImenuStamp;
                #endregion

                bool resposta = await _imenuItemRolRepository.Editar(imenuItemEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar menu item role");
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
                var menuEncontrado = await _imenuItemRolRepository.Obter(u =>
                    u.ImenuItemRolId == Convert.ToInt32(id));
                if (menuEncontrado == null)
                {
                    throw new TaskCanceledException(" Menu item role não existe");
                }

                bool resposta = await _imenuItemRolRepository.Eliminar(menuEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar menu item role");

                return resposta;
            }
            catch
            {
                throw;
            }
        }
    }
}

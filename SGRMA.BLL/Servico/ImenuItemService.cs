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
    public class ImenuItemService : IImenuItemService
    {
        private readonly IGenericRepository<ImenuItem> _imenuItemRepository;
        private readonly IMapper _mapper;

        public ImenuItemService(IGenericRepository<ImenuItem> imenuItemRepository, IMapper mapper)
        {
            _imenuItemRepository = imenuItemRepository;
            _mapper = mapper;
        }
        public async Task<List<ImenuItemDto>> Lista()
        {
            try
            {
                var listaImenuItem = await _imenuItemRepository.Consultar();
                return _mapper.Map<List<ImenuItemDto>>(listaImenuItem.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<ImenuItemDto> CriarSubmenu(ImenuItemDto modelo)
        {
            try
            {
                var menuItemCriado = await _imenuItemRepository.Criar(_mapper.Map<ImenuItem>(modelo));
                if (menuItemCriado.ImenuItemStamp == 0)
                {
                    throw new TaskCanceledException("Não foi possivel criar submenu");
                }

                var query = await _imenuItemRepository.Consultar(u => u.ImenuItemStamp == menuItemCriado.ImenuItemStamp);
                menuItemCriado = query.First();

                return _mapper.Map<ImenuItemDto>(menuItemCriado);

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<bool> EditarSubmenu(ImenuItemDto modelo)
        {
            try
            {
                var submenuModelo = _mapper.Map<ImenuItem>(modelo);
                var menuEncontrado = await _imenuItemRepository.Obter(u => u.ImenuItemStamp == modelo.ImenuItemStamp);
                if (menuEncontrado == null)
                {
                    throw new TaskCanceledException("Menu não existe");
                }
                #region Passarem de Parametro
                menuEncontrado.Text = submenuModelo.Text;
                menuEncontrado.Icon = submenuModelo.Icon;
                menuEncontrado.RouterLink = submenuModelo.RouterLink;
                menuEncontrado.ImenuStamp = submenuModelo.ImenuStamp;
                #endregion

                bool resposta = await _imenuItemRepository.Editar(menuEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar menu");
                return resposta;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<bool> EliminarSubmenu(int id)
        {
            try
            {
                var menuEncontrado = await _imenuItemRepository.Obter(u =>
                    u.ImenuItemStamp == id);
                if (menuEncontrado == null)
                {
                    throw new TaskCanceledException("Submenu não existe");
                }

                bool resposta = await _imenuItemRepository.Eliminar(menuEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar submenu");

                return resposta;
            }
            catch
            {
                throw;
            }
        }


    }
}

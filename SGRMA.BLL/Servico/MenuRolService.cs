using SGRMA.BLL.Servico.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SGRMA.DTO;
using AutoMapper;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class MenuRolService: IMenuRolService
    {
        private readonly IGenericRepository<MenuRol> _menuRolRepository;
        private readonly IMapper _mapper;

        public MenuRolService(IGenericRepository<MenuRol> menuRolRepository, IMapper mapper)
        {
            _menuRolRepository = menuRolRepository;
            _mapper = mapper;
        }
        public async Task<List<MenuRolDto>> Lista()
        {
            try
            {
                var lista = await _menuRolRepository.Consultar();
                return _mapper.Map<List<MenuRolDto>>(lista.ToList());
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<MenuRolDto> Criar(MenuRolDto modelo)
        {
            try
            {
                var menu = _mapper.Map<MenuRol>(modelo);

                var menuItemCriado = await _menuRolRepository.Criar(menu);
                if (menuItemCriado.IdMenuRol == 0)
                {
                    throw new TaskCanceledException("Não foi possivel criar menu rol");
                }


                var query = await _menuRolRepository.Consultar(u => u.IdMenuRol == menuItemCriado.IdMenuRol);
                menuItemCriado = query.First();



                return _mapper.Map<MenuRolDto>(menuItemCriado);

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<bool> Editar(MenuRolDto modelo)
        {
            try
            {
                var menuRolModelo = _mapper.Map<MenuRolDto>(modelo);
                var menuRolEncontrado = await _menuRolRepository.Obter(u => u.IdMenuRol == modelo.IdMenuRol);
                if (menuRolEncontrado == null)
                {
                    throw new TaskCanceledException("Não existe");
                }
                #region Passarem de Parametro
                menuRolEncontrado.IdMenuRol = modelo.IdMenuRol;
                menuRolEncontrado.ImenuStamp = modelo.ImenuStamp;
                menuRolEncontrado.RolStamp = modelo.RolStamp;
        #endregion

        bool resposta = await _menuRolRepository.Editar(menuRolEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar menu role");
                return resposta;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var menuEncontrado = await _menuRolRepository.Obter(u =>
                    u.IdMenuRol == Convert.ToInt32(id));
                if (menuEncontrado == null)
                {
                    throw new TaskCanceledException(" Menu role não existe");
                }

                bool resposta = await _menuRolRepository.Eliminar(menuEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar menu role");

                return resposta;
            }
            catch
            {
                throw;
            }
        }
    }
}

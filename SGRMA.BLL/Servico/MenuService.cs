using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class MenuService: IMenuService
    {
        private readonly IGenericRepository<Imenu> _menuRepository;
        private readonly IMapper _mapper;

        public MenuService(IGenericRepository<Imenu> menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public async Task<List<MenuDto>> Lista(string idUtilizador)
        {

            var qry = $"select * from Utilizador u join MenuRol mr on u.idRol=mr.idRol join Menu m on mr.idMenu=m.idMenu where idUtilizador='{idUtilizador}'";
            var listaMenu = await _menuRepository.GetDataTable(qry);

            try
            {
                var menuList = ListaMenus(listaMenu);
                return menuList;
            }
            catch
            {
                throw;
            }
        }

       
        public async Task<MenuDto> Criar(MenuDto modelo)
        {
            try
            {
                var menuCriado = await _menuRepository.Criar(_mapper.Map<Imenu>(modelo));
                if (menuCriado.ImenuStamp==0)
                {
                    throw new TaskCanceledException("Nao foi possivel criar menu");
                }

                var query = await _menuRepository.Consultar(u => u.ImenuStamp == menuCriado.ImenuStamp);
                menuCriado = query.First();

                return _mapper.Map<MenuDto>(menuCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(ImenuDto modelo)
        {
            try
            {
                var menuModelo = _mapper.Map<Imenu>(modelo);
                var menuEncontrado = await _menuRepository.Obter(u => u.ImenuStamp == modelo.ImenuStamp);
                if (menuEncontrado == null)
                {
                    throw new TaskCanceledException("Menu nao existe");
                }

                //menuEncontrado.Nome = menuModelo.Nome;
                bool resposta = await _menuRepository.Editar(menuEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar menu");
                return resposta;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<bool> Eliminar(int id)
        {
            try
            {
                var menuEncontrado = await _menuRepository.Obter(u =>
                    u.ImenuStamp == id);
                if (menuEncontrado == null)
                {
                    throw new TaskCanceledException("Menu nao existe");
                }

                bool resposta = await _menuRepository.Eliminar(menuEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar menu");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        private List<MenuDto> ListaMenus(DataTable listaMenus)
        {
            var menuList = new List<MenuDto>();
            foreach (var listaMenu in listaMenus.AsEnumerable())
            {
                var menuDto = new MenuDto
                {
                    IdMenu = Convert.ToInt32(listaMenu["idMenu"]),
                    Nome = listaMenu["nome"].ToString(),
                    Icon = listaMenu["icon"].ToString(),
                    Url = listaMenu["url"].ToString()
                };

                menuList.Add(menuDto);
            }

            return menuList;
        }
    }
}

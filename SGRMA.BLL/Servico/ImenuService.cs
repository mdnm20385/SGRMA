using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Org.BouncyCastle.Ocsp;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.DTO.MenuCore;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class ImenuService : IImenuService
    {
        private readonly IGenericRepository<Imenu> _imenuRepository; 
        private readonly IGenericRepository<MenuRol> _menuRolRepository;
        private readonly IGenericRepository<ImenuItem> _imenuItemRepository;
        private readonly IMapper _mapper;
        private readonly IMenuRolService _menuRolService;
        
        public ImenuService(IGenericRepository<Imenu> imenuRepository, IMapper mapper, IMenuRolService menuRolService, IGenericRepository<MenuRol> menuRolRepository, IGenericRepository<ImenuItem> imenuItemRepository)
        {
            _imenuRepository = imenuRepository;
            _mapper = mapper;
            _menuRolService = menuRolService;
            _menuRolRepository = menuRolRepository;
            _imenuItemRepository = imenuItemRepository;
        }

        public async Task<List<ImenuDto>> Lista(string userchave)
        {
            try
            {
                var qry = $"select * from usuar u join MenuRol mr on u.rolStamp=mr.rolStamp join IMenu im on mr.IMenuStamp=im.IMenuStamp where userchave='{userchave!.Trim()}'";
                var listaMenu = await _imenuRepository.GetDataTable(qry);
                var listaImenu = ListaMenus(listaMenu);
                return listaImenu;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private List<ImenuDto> ListaMenus(DataTable listaMenus)
        {
            var menuList = new List<ImenuDto>();
            foreach (var listaMenu in listaMenus.AsEnumerable())
            {
                var imenuDto = new ImenuDto();

                imenuDto.ImenuStamp = Convert.ToInt32(listaMenu["IMenuStamp"]);
                imenuDto.Text = listaMenu["text"].ToString();
                imenuDto.Icon = listaMenu["icon"].ToString();
                imenuDto.RouterLink = listaMenu["routerLink"].ToString();
                imenuDto.ImenuItems = GetImenuItem(Convert.ToInt32(listaMenu["IMenuStamp"]), listaMenu["rolStamp"].ToString());
                menuList.Add(imenuDto);
            }

            return menuList;
        }

        
        private List<ImenuItemDto> GetImenuItem(int imenuStamp,string rolStamp)
        {
            var qry = $"select * from IMenuItem im join IMenuItemRol mir on im.IMenuItemStamp=mir.IMenuItemStamp join Rol r on mir.rolStamp=r.rolStamp where mir.IMenuStamp={imenuStamp} and r.rolStamp='{rolStamp!.Trim()}'";
            var listaImenuItem =  _imenuItemRepository.GetObjectList(qry)!.Result;
            var lista=_mapper.Map<List<ImenuItem>, List<ImenuItemDto>>(listaImenuItem);
            return lista;
        }

        public async Task<List<NavDataDto>> ListaCoreMenu(string userchave, bool develop)
        {
            try
            {
                var qry = $"select * from usuar u join MenuRol mr on u.rolStamp=mr.rolStamp join IMenu im on mr.IMenuStamp=im.IMenuStamp where userchave='{userchave!.Trim()}'";
                var listaMenu = await _imenuRepository.GetDataTable(qry);
                var listaImenu = DataTableToListaCoreMenu(listaMenu,develop);
                return listaImenu;
            }
            catch(Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
        private List<NavDataDto> DataTableToListaCoreMenu(DataTable listaMenus, bool develop)
        {
            var navDataList = new List<NavDataDto>();

            foreach (var listaMenu in listaMenus.AsEnumerable())
            {
                var navDataDto = new NavDataDto();
                navDataDto.Name = listaMenu["text"].ToString();
                navDataDto.Url = listaMenu["routerLink"].ToString();
                navDataDto.Icon= listaMenu["icon"].ToString();
                if (navDataDto.Name!.Contains("Dashboard"))
                {
                    navDataDto.IconComponent = new IconComponentDto { Name = "cil-speedometer" };
                    navDataDto.Badge = new BadgeDto { Color = "info" };
                }
                else
                {
                    //navDataDto.IconComponent = new IconComponentDto { Name = listaMenu["icon"].ToString() };
                }

                navDataDto.Children = GetNavDataItem(Convert.ToInt32(listaMenu["IMenuStamp"]), listaMenu["rolStamp"].ToString(),develop);
                navDataList.Add(navDataDto);
            }

            return navDataList;
        }

        private List<NavDataItemDto> GetNavDataItem(int imenuStamp, string rolStamp,bool develop)
        {
            var lista = new List<NavDataItemDto>();
            string qry = develop ? $"select * from IMenuItem im join IMenuItemRol mir on im.IMenuItemStamp=mir.IMenuItemStamp join Rol r on mir.rolStamp=r.rolStamp where mir.IMenuStamp={imenuStamp} and r.rolStamp='{rolStamp!.Trim()}'" : $"select * from IMenuItem im join IMenuItemRol mir on im.IMenuItemStamp=mir.IMenuItemStamp join Rol r on mir.rolStamp=r.rolStamp where mir.IMenuStamp={imenuStamp} and r.rolStamp='{rolStamp!.Trim()}' and text<>'Menu' and text<>'Activar Utilizador' and text<>'Reset Senha'";

            var listaNavDataItem = _imenuRepository.GetDataTable(qry)!.Result;
            foreach (var listaMenu in listaNavDataItem.AsEnumerable())
            {
                var imenuDto = new NavDataItemDto();
                imenuDto.Name = listaMenu["text"].ToString();
                imenuDto.Url = listaMenu["routerLink"].ToString();
                imenuDto.Icon = listaMenu["icon"].ToString();
                lista.Add(imenuDto);
            }

            return lista;
        }

        public async Task<List<ImenuDto>> GetLista()
        {
            var qry = "select * from IMenu";
            var menuDt = await _imenuRepository.GetObjectList(qry);
           return _mapper.Map<List<Imenu>, List<ImenuDto>>(menuDt);
        }

        public async Task<List<ImenuDto>> GetMenu(string descricao)
        {
            try
            {
                var qry = string.Empty;

                qry = !string.IsNullOrEmpty(descricao) ? $@"select * from IMenu where lTrim(rTrim(text)) like '%{descricao.Trim()}%'
                            order by IMenuStamp" : "select  * from IMenu order by text";

                var menu = await _imenuRepository.GetObjectList(qry);
                var menuList = _mapper.Map<List<Imenu>, List<ImenuDto>>(menu);
                var result =await GetMenuList(menuList);
                return  result;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private async Task<List<ImenuDto>> GetMenuList(List<ImenuDto> menu)
        {
            foreach (var imenu in menu)
            {
                imenu.ImenuItems = await GetImenuItemList(imenu.ImenuStamp);
            }

            return menu;
        }

        private async Task<List<ImenuItemDto>> GetImenuItemList(int imenuStamp)
        {
            var qry = $"select * from ImenuItem where ImenuStamp={imenuStamp}";
            var imenuItemDt = await _imenuItemRepository.GetObjectList(qry);
            var result= _mapper.Map<List<ImenuItem>, List<ImenuItemDto>>(imenuItemDt);
            return result;
        }
        

        public async Task<ImenuDto> Criar(ImenuDto modelo)
        {
            try
            {
                var menuCriado = new Imenu();
                using (var dbtransaction = _imenuRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        menuCriado = await _imenuRepository.Criar(_mapper.Map<Imenu>(modelo));
                        if (menuCriado.ImenuStamp == 0)
                        {
                            throw new TaskCanceledException("Nao foi possivel criar menu");
                        }

                        var query = await _imenuRepository.Consultar(u => u.ImenuStamp == menuCriado.ImenuStamp);
                        menuCriado = query.First();

                        var menuRol = new MenuRolDto();
                        menuRol.ImenuStamp = menuCriado.ImenuStamp;
                        menuRol.RolStamp = modelo.RolStamp;
                        var menuRolCriado = await _menuRolService.Criar(menuRol);

                        dbtransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }
                
                return _mapper.Map<ImenuDto>(menuCriado);

            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    throw new TaskCanceledException(ex.InnerException.Message);
                }
                else
                {
                    throw new TaskCanceledException(ex.Message);
                }
            }
        }

       

        public async Task<bool> Editar(ImenuDto modelo)
        {
            bool resposta = false;
            try
            {
                using (var dbtransaction = _imenuRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        var menuModelo = _mapper.Map<Imenu>(modelo);
                        var menuEncontrado = await _imenuRepository.Obter(u => u.ImenuStamp == modelo.ImenuStamp);
                        if (menuEncontrado == null)
                        {
                            throw new TaskCanceledException("Menu não existe");
                        }

                        #region Passarem de Parametro

                        menuEncontrado.Text = menuModelo.Text;
                        menuEncontrado.Icon = menuModelo.Icon;
                        menuEncontrado.RouterLink = menuModelo.RouterLink;

                        #endregion

                         resposta = await _imenuRepository.Editar(menuEncontrado);
                        if (!resposta)
                            throw new TaskCanceledException("Nao foi possivel actualizar menu");

                        //var menuRol = new MenuRolDto();
                        //var menuRolEncontrado= _menuRolRepository.Obter()
                        //menuRol.ImenuStamp = menuCriado.ImenuStamp;
                        //menuRol.RolStamp = modelo.RolStamp;
                        //var menuRolCriado = await _menuRolService.Criar(menuRol);


                        dbtransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }

                    
                }
                return resposta;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    throw new TaskCanceledException(ex.InnerException.Message);
                }
                else
                {
                    throw new TaskCanceledException(ex.Message);
                }
            }
        }

        public async Task<bool> Eliminar(int id)
        {
            try
            {
                var menuEncontrado = await _imenuRepository.Obter(u =>
                    u.ImenuStamp == id);
                if (menuEncontrado == null)
                {
                    throw new TaskCanceledException("Menu nao existe");
                }

                bool resposta = await _imenuRepository.Eliminar(menuEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar menu");

                return resposta;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
    }
}

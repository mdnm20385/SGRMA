using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.DTO.MenuCore;
using SGRMA.Model;
using SGRMA.Model.MenuCore;

namespace SGRMA.BLL.Servico
{
    public class ImenuService : IImenuService
    {
        private readonly IGenericRepository<Imenu> _imenuRepository;
        private readonly IMapper _mapper;

        public ImenuService(IGenericRepository<Imenu> imenuRepository, IMapper mapper)
        {
            _imenuRepository = imenuRepository;
            _mapper = mapper;
        }

        public async Task<List<ImenuDto>> Lista(string userchave)
        {
            try
            {
                var qry = $"select * from usuar u join MenuRol mr on u.rolStamp=mr.rolStamp join IMenu im on mr.IMenuStamp=im.IMenuStamp where userchave='{userchave!.Trim()}'";
                var listaMenu = await _imenuRepository.GetDataTable(qry);
                var listaImenu = ListaMenus(listaMenu);
                //var listaImenu = await _imenuRepository.Consultar();
                //var list = listaImenu.Include(x => x.ImenuItems);
                //return _mapper.Map<List<ImenuDto>>(list.ToList());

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
            var lista = new List<ImenuItemDto>();
            var qry = $"select * from IMenuItem im join IMenuItemRol mir on im.IMenuItemStamp=mir.IMenuItemStamp join Rol r on mir.rolStamp=r.rolStamp where mir.IMenuStamp={imenuStamp} and r.rolStamp='{rolStamp!.Trim()}'";
            var listaImenuItem =  _imenuRepository.GetDataTable(qry)!.Result;
            foreach (var listaMenu in listaImenuItem.AsEnumerable())
            {
                var imenuDto = new ImenuItemDto();
                imenuDto.ImenuItemStamp = Convert.ToInt32(listaMenu["ImenuItemStamp"]);
                imenuDto.Text = listaMenu["text"].ToString();
                imenuDto.Icon = listaMenu["icon"].ToString();
                imenuDto.RouterLink = listaMenu["routerLink"].ToString();
                lista.Add(imenuDto);
            }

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
            var menuDt = await _imenuRepository.GetDataTable(qry);
            List<ImenuDto> menuList = new List<ImenuDto>();
            foreach (DataRow dr in menuDt.Rows)
            {
                ImenuDto imenuItem = new ImenuDto();
                imenuItem.ImenuStamp = Convert.ToInt32(dr["ImenuStamp"]);
                imenuItem.Text = dr["Text"].ToString();
                imenuItem.Icon = dr["Icon"].ToString();
                imenuItem.RouterLink = dr["RouterLink"].ToString();
                menuList.Add(imenuItem);
            }

            return menuList;
        }

        public async Task<List<ImenuDto>> GetMenu(string descricao)
        {
            try
            {
                var qry = string.Empty;

                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from IMenu where lTrim(rTrim(text)) like '%{descricao.Trim()}%'
                            order by IMenuStamp";
                }
                else
                {
                    qry = $@"select  * from IMenu 
                            order by text";
                }


                //var menuDt = await _imenuRepository.GetObjectPagination(currentNumber, pagesize, qry.Trim());
                //var result = ConvertToPaginationImenuDto(menuDt);
                var menuDt = await _imenuRepository.GetDataTable(qry);
                var result = await GetImenuDt(menuDt);
                return  result;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private async Task<List<ImenuDto>> GetImenuDt(DataTable menuDt)
        {
            var imenuList=new List<ImenuDto>();
            foreach (var dr in menuDt.AsEnumerable())
            {
                var menu = GetMenuDtDr(dr);
                imenuList.Add(menu);
            }
            return imenuList;
        }

        private ImenuDto GetMenuDtDr(DataRow dr)
        {
            var imenu = new ImenuDto();
            imenu.ImenuStamp = !string.IsNullOrEmpty(dr["ImenuStamp"].ToString()) ? Convert.ToInt32(dr["ImenuStamp"]) : 0;
            imenu.Text = dr["text"].ToString()!.Trim();
            imenu.Icon = dr["icon"].ToString()!.Trim();
            imenu.RouterLink = dr["routerLink"].ToString()!.Trim();
            imenu.ImenuItems = GetImenuItems(imenu.ImenuStamp).Result;
            return imenu;
        }

        private async Task<PaginationResponse<List<ImenuDto>>> ConvertToPaginationImenuDto(DAL.Repository.PaginationResponse<List<Imenu>> menu)
        {
            try
            {
                var data = GetConvertToImenuDto(menu.Data);
                var result = new PaginationResponse<List<ImenuDto>>(menu.TotalCount, data, menu.CurrentPageNumber, menu.PageSize);

                return result;
            }
            catch(Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private List<ImenuDto> GetConvertToImenuDto(List<Imenu> menuData)
        {
            var listImenuDto = new List<ImenuDto>();
            foreach (var menu in menuData)
            {
                var manceboDto = GetImenu(menu);
                listImenuDto.Add(manceboDto);
            }

            return listImenuDto;
        }

        private ImenuDto GetImenu(Imenu menu)
        {
            var imenudto = new ImenuDto();
            imenudto.ImenuStamp = menu.ImenuStamp;
            imenudto.Text = menu.Text;
            imenudto.Icon = menu.Icon;
            imenudto.RouterLink = menu.RouterLink;
            imenudto.ImenuItems = GetImenuItems(menu.ImenuStamp).Result;
            return imenudto;
        }

        private async Task<List<ImenuItemDto>> GetImenuItems(int menuImenuStamp)
        {
            var qry =$"select * from ImenuItem where ImenuStamp={menuImenuStamp}";
            var imenuItemDt = await _imenuRepository.GetDataTable(qry);

            List<ImenuItemDto> imenuItemList = new List<ImenuItemDto>();
            
            foreach (DataRow dr in imenuItemDt.Rows)
            {
                ImenuItemDto imenuItem = new ImenuItemDto();
                imenuItem.ImenuItemStamp = Convert.ToInt32(dr["ImenuItemStamp"]);
                imenuItem.ImenuStamp = Convert.ToInt32(dr["ImenuStamp"]);
                imenuItem.Text = dr["text"].ToString(); 
                imenuItem.Icon = dr["icon"].ToString();
                imenuItem.RouterLink = dr["routerLink"].ToString();
                imenuItemList.Add(imenuItem);
            }
            return imenuItemList;
        }

        public async Task<ImenuDto> Criar(ImenuDto modelo)
        {
            try
            {
                var menuCriado = await _imenuRepository.Criar(_mapper.Map<Imenu>(modelo));
                if (menuCriado.ImenuStamp==0)
                {
                    throw new TaskCanceledException("Nao foi possivel criar menu");
                }

                var query = await _imenuRepository.Consultar(u => u.ImenuStamp == menuCriado.ImenuStamp);
                menuCriado = query.First();

                return _mapper.Map<ImenuDto>(menuCriado);

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

       

        public async Task<bool> Editar(ImenuDto modelo)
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

                bool resposta = await _imenuRepository.Editar(menuEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar menu");
                return resposta;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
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

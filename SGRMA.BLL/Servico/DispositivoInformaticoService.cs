using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;
using SGRMA.BLL.GetObject.Rsa;
using SGRMA.BLL.GetObject.Key;

namespace SGRMA.BLL.Servico
{
    public class DispositivoInformaticoService : IDispositivoInformaticoService
    {
        private readonly IGenericRepository<DispositivoInformatico> _dispositivoInformaticoRepository;
        private readonly IMapper _mapper;

        public DispositivoInformaticoService(IGenericRepository<DispositivoInformatico> dispositivoInformaticoRepository, IMapper mapper)
        {
            _dispositivoInformaticoRepository = dispositivoInformaticoRepository;
            _mapper = mapper;
        }
        public async Task<List<DispositivoInformaticoDto>> Lista()
        {
            try
            {
                var listaDispositivoInformatico = await _dispositivoInformaticoRepository.Consultar();
                return _mapper.Map<List<DispositivoInformaticoDto>>(listaDispositivoInformatico.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<PaginationResponse<List<DispositivoInformaticoDto>>> Lista(string descricao, int currentNumber, int pagesize)
        {
            try
            {
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;

                var qry = string.Empty;  
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"
                            select count(*) from DispositivoInformatico where marcaDispositivo<>'HP Proliant 350 ML' and lTrim(rTrim(cprm))  like '%{descricao.Trim()}%'

                            select * from DispositivoInformatico where marcaDispositivo<>'HP Proliant 350 ML' and lTrim(rTrim(cprm)) like '%{descricao.Trim()}%'
                            order by codDispositivo 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"
                            select count(*) from DispositivoInformatico where marcaDispositivo<>'HP Proliant 350 ML'

                            select * from DispositivoInformatico where marcaDispositivo<>'HP Proliant 350 ML'
                            order by codDispositivo 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }

                var dispositivoInformaticoDto = await _dispositivoInformaticoRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = ConvertToPaginationDispositivoInformaticoDto(dispositivoInformaticoDto);
                return await result;
            }
            catch
            {
                throw;
            }
        }
        
        private async Task<PaginationResponse<List<DispositivoInformaticoDto>>> ConvertToPaginationDispositivoInformaticoDto(DAL.Repository.PaginationResponse<List<DispositivoInformatico>> dispositivo)
        {
            var data = GetConvertToDispositivoInformaticoDto(dispositivo.Data);

            var result = new PaginationResponse<List<DispositivoInformaticoDto>>(dispositivo.TotalCount, data, dispositivo.CurrentPageNumber, dispositivo.PageSize);

            return result;
        }
        
        private List<DispositivoInformaticoDto> GetConvertToDispositivoInformaticoDto(List<DispositivoInformatico> dispositivoData)
        {
            var listDispositivoInformatico = new List<DispositivoInformaticoDto>();

            foreach (var dispositivo in dispositivoData)
            {
                var dispositivoInformaticoDto = GetDispositivoInformatico(dispositivo);
                listDispositivoInformatico.Add(dispositivoInformaticoDto);
            }
            return listDispositivoInformatico;
        }

        private DispositivoInformaticoDto GetDispositivoInformatico(DispositivoInformatico dispositivo)
        {
            var dispo = new DispositivoInformaticoDto();
            dispo.CodDispositivo = dispositivo.CodDispositivo;
            dispo.DispositivoStamp = dispositivo.DispositivoStamp;
            dispo.DispositivoDescricao = dispositivo.DispositivoDescricao;
            dispo.MarcaDispositivo = dispositivo.MarcaDispositivo;
            dispo.Computador = dispositivo.Computador;
            dispo.Celular = dispositivo.Celular;
            dispo.Servidor = dispositivo.Servidor;
            dispo.EnderecoMacEthernet = dispositivo.EnderecoMacEthernet;
            dispo.EnderecoMacWifi = dispositivo.EnderecoMacWifi;
            dispo.HdDispositivo = dispositivo.HdDispositivo;
            dispo.RamDispositivo = dispositivo.RamDispositivo;
            dispo.SoDispositivo = dispositivo.SoDispositivo;
            dispo.SenhaDispositivo = dispositivo.SenhaDispositivo;
            dispo.Cprm = dispositivo.Cprm;
            dispo.NomeUtilizador = dispositivo.NomeUtilizador;
            dispo.ComputerAndUsername = dispositivo.ComputerAndUsername;
            dispo.Funciona = dispositivo.Funciona;
            dispo.Qcriou = dispositivo.Qcriou;
            dispo.Qcdatahora = dispositivo.Qcdatahora;
            dispo.Qalterou = dispositivo.Qalterou;
            dispo.Qadatahora = dispositivo.Qadatahora;
            dispo.IpAddress = dispositivo.IpAddress;
            return dispo;
        }

        public async Task<DispositivoInformaticoDto> Criar(DispositivoInformaticoDto modelo)
        {
            try
            {
                modelo.DispositivoStamp = Pbl.Stamp().Trim();
                Validacao(modelo);

                var txtKeys = TxtKeys.Key().Trim();
                modelo.SenhaDispositivo = EncryptDecrypt.RsaEncrypt(modelo.SenhaDispositivo, txtKeys);

                modelo.Qalterou = "";
                modelo.ComputerAndUsername= modelo.DispositivoDescricao + "\\" + modelo.NomeUtilizador;
                var dispositivoCriado = await _dispositivoInformaticoRepository.Criar(_mapper.Map<DispositivoInformatico>(modelo));
                if (string.IsNullOrEmpty(dispositivoCriado.DispositivoStamp))
                {
                    throw new TaskCanceledException("Não foi possivel criar dispositivo");
                }

                var query = await _dispositivoInformaticoRepository.Consultar(u => u.DispositivoStamp == dispositivoCriado.DispositivoStamp);
                dispositivoCriado = query.First();

                return _mapper.Map<DispositivoInformaticoDto>(dispositivoCriado);

            }
            catch
            {
                throw;
            }
        }
        #region Validacao
        private void Validacao(DispositivoInformaticoDto modelo)
        {
            if (CheckMacConfig(modelo.EnderecoMacEthernet).first)
            {
                modelo.EnderecoMacEthernet = CheckMacConfig(modelo.EnderecoMacEthernet).last;
            }

            if (CheckMacConfig(modelo.EnderecoMacWifi).first)
            {
                modelo.EnderecoMacWifi = CheckMacConfig(modelo.EnderecoMacWifi).last;
            }

            if (CheckHdRam(modelo.HdDispositivo).first)
            {
                modelo.HdDispositivo = CheckHdRam(modelo.HdDispositivo).last;
            }
            if (CheckHdRam(modelo.RamDispositivo).first)
            {
                modelo.RamDispositivo = CheckHdRam(modelo.RamDispositivo).last;
            }

            if (!CheckHdRamNr(modelo.HdDispositivo))
            {
                modelo.HdDispositivo = modelo.HdDispositivo.Trim(new char[] { ' ', 'G', 'B' });
            }
            if (!CheckHdRamNr(modelo.RamDispositivo))
            {
                modelo.RamDispositivo = modelo.RamDispositivo.Trim(new char[] { ' ', 'G', 'B' });
            }

            if (!string.IsNullOrEmpty(modelo.IpAddress.Trim()))
            {
                if (CheckIpEstatistico(modelo.IpAddress.Trim()).first)
                {
                    modelo.IpAddress = CheckIpEstatistico(modelo.IpAddress.Trim()).last;
                }
            }
        }

        #endregion

       

        public async Task<bool> Editar(DispositivoInformaticoDto modelo)
        {
            try
            {
                Validacao(modelo);
                var dispositivoModelo = _mapper.Map<DispositivoInformatico>(modelo);
                var dispositivoEncontrado = await _dispositivoInformaticoRepository.Obter(u => u.DispositivoStamp == modelo.DispositivoStamp);
                if (dispositivoEncontrado == null)
                {
                    throw new TaskCanceledException("Dispositivo não existe");
                }
                #region Passarem de Parametro
                dispositivoEncontrado.CodDispositivo = dispositivoModelo.CodDispositivo;
                dispositivoEncontrado.DispositivoDescricao = dispositivoModelo.DispositivoDescricao;
                dispositivoEncontrado.MarcaDispositivo = dispositivoModelo.MarcaDispositivo;
                dispositivoEncontrado.Computador = dispositivoModelo.Computador;
                dispositivoEncontrado.Celular = dispositivoModelo.Celular;
                dispositivoEncontrado.Servidor = dispositivoModelo.Servidor;
                dispositivoEncontrado.EnderecoMacEthernet = dispositivoModelo.EnderecoMacEthernet;
                dispositivoEncontrado.EnderecoMacWifi = dispositivoModelo.EnderecoMacWifi;
                dispositivoEncontrado.HdDispositivo = dispositivoModelo.HdDispositivo;
                dispositivoEncontrado.RamDispositivo = dispositivoModelo.RamDispositivo;
                dispositivoEncontrado.SoDispositivo = dispositivoModelo.SoDispositivo;
               // dispositivoEncontrado.SenhaDispositivo = dispositivoModelo.SenhaDispositivo;
                dispositivoEncontrado.Cprm = dispositivoModelo.Cprm;
                dispositivoEncontrado.NomeUtilizador = dispositivoModelo.NomeUtilizador;
                dispositivoEncontrado.ComputerAndUsername = modelo.DispositivoDescricao + "\\" + modelo.NomeUtilizador;
                dispositivoEncontrado.Funciona = dispositivoModelo.Funciona;
                //dispositivoEncontrado.Qcriou = dispositivoModelo.Qcriou;
                //dispositivoEncontrado.Qcdatahora = dispositivoModelo.Qcdatahora;
                dispositivoEncontrado.Qalterou = dispositivoModelo.Qalterou;
                dispositivoEncontrado.Qadatahora = dispositivoModelo.Qadatahora;
                dispositivoEncontrado.IpAddress = dispositivoModelo.IpAddress;
                #endregion

                bool resposta = await _dispositivoInformaticoRepository.Editar(dispositivoEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar DispositivoInformatico");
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
                var dispositivoEncontrado = await _dispositivoInformaticoRepository.Obter(u =>
                    u.DispositivoStamp == id.Trim());
                if (dispositivoEncontrado == null)
                {
                    throw new TaskCanceledException("DispositivoInformatico nao existe");
                }

                bool resposta = await _dispositivoInformaticoRepository.Eliminar(dispositivoEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar DispositivoInformatico");

                return resposta;
            }
            catch
            {
                throw;
            }
        }
        public async Task<int> GetMaxCodigo()
        {
            int codlocalid = await _dispositivoInformaticoRepository.Maxiomo("DispositivoInformatico", "codDispositivo", "");
            return codlocalid;
        }

        public async Task<string> GetIpAddress()
        {
            var qry = "select  * from DispositivoInformatico where codDispositivo=(select ISNULL(max(codDispositivo),0) from DispositivoInformatico)";
            var dispositivoDt = await _dispositivoInformaticoRepository.GetDataTable(qry);
            var result = dispositivoDt.Rows[0]["ipAddress"].ToString();

            var newIpaddress = await GetNewIpaddress(result);

            return newIpaddress;
        }

        private (bool first, string last) CheckIpEstatistico(string ip)
        {
            return ip.Contains(".") ? (first: true, last: ip) : (first: false, last: ip);
        }

        private bool CheckHdRamNr(string hd)
        {
            int myInt;
            bool isNumerical = int.TryParse(hd, out myInt);
            return isNumerical;
        }

        private (bool first, string last) CheckHdRam(string hd)
        {
            if (hd.Contains("GB"))
            {
                var hd1 = hd.Replace("GB", " GB");
                return (first: true, hd1);
            }
            else if (!hd.Contains("GB"))
            {
                var hd1 = hd + " GB";
                return (first: true, hd1);
            }
            else
            {
                return (first: false, "");
            }

        }

        private (bool first, string last) CheckMacConfig(string mac)
        {
            try
            {
                if (mac.Contains("-"))
                {
                    char ch = '-';
                    int freq = Regex.Matches(mac, ch.ToString()).Count;
                    if (freq != 5)
                    {
                        var error = "A configuração do MAC deve ter 5 hifens ";
                        return (first: false, last: "");
                    }
                    return (first: true, last: mac);
                }
                else if (mac.Contains(":"))
                {
                    var mac1 = mac.Replace(":", "");
                    StringBuilder sb = new StringBuilder(mac1);
                    for (int i = sb.Length - 2; i >= 2; i -= 2)
                    {
                        sb.Insert(i, '-');
                    }
                    string macAddress = sb.ToString();
                    return (first: true, last: macAddress);
                }
                else
                {
                    var error = "A configuração do MAC está errada: ";
                    return (first: false, last: "");
                }

            }
            catch
            {
                return (first: false, last: "");
            }
        }

        private async Task<string> GetNewIpaddress(string ipAddress)
        {
            string shortened = ipAddress.Substring(0, ipAddress.LastIndexOf(".", StringComparison.Ordinal) + 1);
            
            string[] parts = ipAddress.Split('.');
            string lastpart = parts[3];

            int value = Convert.ToInt32(lastpart) + 1;

            string newIpAddress = shortened + value;

            await Task.Delay(1);
            return newIpAddress;
        }
    }
}

using SGRMA.BLL.Servico.Interface;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Text;
using System;
using System.Linq;
using System.Security.Principal;
using Microsoft.Win32;
using System.Net;
using System.Threading.Tasks;
using SGRMA.DTO;
using System.Security.Policy;
using SGRMA.BLL.GetObject;
using SGRMA.Model;
using AutoMapper;
using SGRMA.DAL.Repository.Interface;

namespace SGRMA.BLL.Servico
{
    public class ComputerInfoService: IComputerInfoService
    {
        private readonly IGenericRepository<MacAddressDispositivo> _macRepository;
        private readonly IMapper _mapper;
        public ComputerInfoService(IGenericRepository<MacAddressDispositivo> macRepository, IMapper mapper)
        {
            _macRepository = macRepository;
            _mapper = mapper;
        }
        public async Task<ComputerInfoDto> GetComputerInfo()
        {
            var computer=new ComputerInfoDto();
            computer.ComputerUsername = WindowsIdentity.GetCurrent().Name;
            //computer.ComputerUser = new WindowsPrincipal(WindowsIdentity.GetCurrent());
            GetInternetConnectionProperties(computer);
            computer.ComputerName = Environment.MachineName;
            computer.FullComputerName = Dns.GetHostEntry(computer.ComputerName).HostName;
            computer.WindowsVersion = Environment.OSVersion.ToString();
            computer.WindowsEditon = (string)Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Microsoft\Windows NT\CurrentVersion", "ProductName", null);
            return computer;
        }

        public async Task<ComputerInfoDto> RegisterProtocolHandler()
        {
            var computer= new ComputerInfoDto();
            RegisterProtocolHandler("SGRMConsoleApp", "D:\\Users\\Gaspar\\source\\repos\\SGRM_INFOAPI\\SGRM.ConsoleApp\\bin\\Debug\\net6.0\\SGRM.ConsoleApp.exe");
            TestProtocolHandler("SGRMConsoleApp://");
            return computer;
        }

        public async Task<MacAddressDispositivoDto> Criar(ComputerInfoDto comp)
        {
            try
            {
                var modelo = new MacAddressDispositivoDto();
                modelo.MacAddressDispStamp = comp.MacAddressDispStamp;
                modelo.NomeDisp = comp.FullComputerName;
                modelo.MacAddress = comp.MacAddress;
                modelo.Qcdatahora = Convert.ToDateTime(comp.Data);

                var cprmCriado = await _macRepository.Criar(_mapper.Map<MacAddressDispositivo>(modelo));
                if (string.IsNullOrEmpty(cprmCriado.MacAddressDispStamp))
                {
                    throw new TaskCanceledException("Não foi possivel criar mac address da maquina");
                }

                var query = await _macRepository.Consultar(u => u.MacAddressDispStamp == cprmCriado.MacAddressDispStamp);
                cprmCriado = query.First();

                return _mapper.Map<MacAddressDispositivoDto>(cprmCriado);

            }
            catch(Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private void RegisterProtocolHandler(string protocol, string applicationPath)
        {
            using (RegistryKey key = Registry.ClassesRoot.CreateSubKey(protocol))
            {
                key.SetValue("", "URL:" + protocol + " Protocol");
                key.SetValue("URL Protocol", "");

                using (RegistryKey commandKey = key.CreateSubKey(@"shell\open\command"))
                {
                    commandKey.SetValue("", applicationPath + " \"%1\"");
                }
            }
        }

        private void TestProtocolHandler(string url)
        {
            try
            {
                System.Diagnostics.Process.Start(url);
                Console.WriteLine("Protocol handler test successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error testing protocol handler: " + ex.Message);
            }
        }

        private ComputerInfoDto GetInternetConnectionProperties(ComputerInfoDto computer)
        {
            try
            {

                var localHost = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(x => x.OperationalStatus == OperationalStatus.Up)
                    .Select(x => new { x.Name, x.Description, x.NetworkInterfaceType }).ToList();
                computer.InternetType = localHost[0].Name;
                computer.InternetTypeAdapter = localHost[0].NetworkInterfaceType.ToString();
                computer.MacAddress = NetworkInterface
                    .GetAllNetworkInterfaces()
                    .Where(nic => nic.OperationalStatus == OperationalStatus.Up && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .Select(nic => nic.GetPhysicalAddress().ToString())
                    .FirstOrDefault();
                computer.MacAddress = GetMacAddressConfig(computer.MacAddress);
                return computer;
            }
            catch (Exception ex)
            {
                return computer;
            }
        }
        private string GetMacAddressConfig(string mac)
        {
            var sb = new StringBuilder(mac);
            for (int i = sb.Length - 2; i >= 2; i -= 2)
            {
                sb.Insert(i, '-');
            }
            string macAddress = sb.ToString();
            return macAddress;
        }
    }
}

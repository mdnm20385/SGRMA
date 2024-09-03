using System.Security.Principal;

namespace SGRMA.DTO
{
    public class ComputerInfoDto
    {
        public string ComputerUsername { get; set; }
        public WindowsPrincipal ComputerUser { get; set; }
        public string ComputerName { get; set; }
        public string FullComputerName { get; set; }
        public string WindowsVersion { get; set; }
        public string WindowsEditon { get; set; }
        public string InternetType { get; set; }
        public string InternetTypeAdapter { get; set; }
        public string MacAddress { get; set; }

        public string MacAddressDispStamp { get; set; }
        public string Username { get; set; }
        public string Data { get; set; }
    }
}

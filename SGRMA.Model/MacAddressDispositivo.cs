using System;

namespace SGRMA.Model
{
    public partial class MacAddressDispositivo
    {
        public string MacAddressDispStamp { get; set; } = null!;
        public string NomeDisp { get; set; } = null!;
        public string MacAddress { get; set; } = null!;
        public string Username { get; set; }
        public DateTime Qcdatahora { get; set; }

    }
}

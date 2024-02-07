using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class DispositivoInformatico
    {
        public decimal CodDispositivo { get; set; }
        public string DispositivoStamp { get; set; }
        public string DispositivoDescricao { get; set; }
        public string MarcaDispositivo { get; set; }
        public bool? Computador { get; set; }
        public bool? Celular { get; set; }
        public bool? Servidor { get; set; }
        public string EnderecoMacEthernet { get; set; }
        public string EnderecoMacWifi { get; set; }
        public string HdDispositivo { get; set; }
        public string RamDispositivo { get; set; }
        public string SoDispositivo { get; set; }
        public string SenhaDispositivo { get; set; }
        public string Cprm { get; set; }
        public string NomeUtilizador { get; set; }
        public string ComputerAndUsername { get; set; }
        public bool? Funciona { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string IpAddress { get; set; }
    }
}

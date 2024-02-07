using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Declaracao
    {
        public decimal CodDeclaracao { get; set; }
        public string DeclaracaoStamp { get; set; }
        public string DeclaracaoNo { get; set; }
        public int TipoDeclaracao { get; set; }
        public string Destinatario { get; set; }
        public string DescricaoDeclaracao { get; set; }
        public string Cprm { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string Mancchave { get; set; }
        public decimal CodDeclaracaoSobRegisto { get; set; }
        public string NrDeclaracaoProvincial { get; set; }
        public string CprmOrigem { get; set; }
        public bool? ActualSistemaOrigem { get; set; }
        public string CprmImpressao { get; set; }
    }
}

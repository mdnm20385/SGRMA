using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class MensagemSms
    {
        public decimal CodMensagemSms { get; set; }
        public string MensagemSmsStamp { get; set; }
        public string TipoSituacao { get; set; }
        public string Mensagem { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
    }
}

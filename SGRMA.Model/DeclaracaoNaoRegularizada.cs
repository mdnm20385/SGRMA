using System;

namespace SGRMA.Model
{
    public class DeclaracaoNaoRegularizada
    {
        public decimal CodDeclaracao { get; set; }
        public string DeclaracaonaoregStamp { get; set; }
        public string Nome { get; set; }
        public string Pai { get; set; }
        public string Mae { get; set; }
        public DateTime Datanasc { get; set; }
        public string Situacao { get; set; }
        public string DeclaracaoNo { get; set; }
        public int TipoDeclaracao { get; set; }
        public string Destinatario { get; set; }
        public string DescricaoDeclaracao { get; set; }
        public string Cprm { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string DeclaracaoNaoReg { get; set; }
    }
}

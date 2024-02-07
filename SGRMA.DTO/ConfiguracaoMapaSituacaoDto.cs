using System;

namespace SGRMA.DTO
{
    public class ConfiguracaoMapaSituacaoDto
    {
        public decimal CodConfiguracaoMapaSituacao { get; set; }
        public string ConfiguracaoMapaSituacaoStamp { get; set; }
        public string Descricao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
    }
}

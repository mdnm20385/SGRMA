using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class TipoGraficoSituacao
    {
        public decimal CodTipoGraficoSituacao { get; set; }
        public string TipoGraficoSituacaoStamp { get; set; }
        public string Descricao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string ConfiguracaoMapaSituacaoStamp { get; set; }
        public string TipoSituacao { get; set; }

        public virtual ConfiguracaoMapaSituacao ConfiguracaoMapaSituacaoStampNavigation { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class ConfiguracaoMapaSituacao
    {
        public ConfiguracaoMapaSituacao()
        {
            TipoGraficoSituacaos = new HashSet<TipoGraficoSituacao>();
        }

        public decimal CodConfiguracaoMapaSituacao { get; set; }
        public string ConfiguracaoMapaSituacaoStamp { get; set; }
        public string Descricao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }

        public virtual ICollection<TipoGraficoSituacao> TipoGraficoSituacaos { get; set; }
    }
}

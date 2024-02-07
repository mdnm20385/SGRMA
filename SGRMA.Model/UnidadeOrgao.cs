using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class UnidadeOrgao
    {
        public decimal CodUnidadeOrgao { get; set; }
        public string UnidadeOrgaoStamp { get; set; }
        public string UnidadeDescricao { get; set; }
        public bool? Cibm { get; set; }
        public bool? EstabelecimentEnsino { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string OrgaoStamp { get; set; }

        public virtual Orgao OrgaoStampNavigation { get; set; }
    }
}

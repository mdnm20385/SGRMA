using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Orgao
    {
        public Orgao()
        {
            Especialidades = new HashSet<Especialidade>();
            UnidadeOrgaos = new HashSet<UnidadeOrgao>();
        }

        public decimal CodOrgao { get; set; }
        public string OrgaoStamp { get; set; }
        public string OrgaoDescricao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }

        public virtual ICollection<Especialidade> Especialidades { get; set; }
        public virtual ICollection<UnidadeOrgao> UnidadeOrgaos { get; set; }
    }
}

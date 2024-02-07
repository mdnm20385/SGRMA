using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Especialidade
    {
        public decimal CodEspecialidade { get; set; }
        public string EspecialidadeStamp { get; set; }
        public string Ramo { get; set; }
        public string Familia { get; set; }
        public string Grupo { get; set; }
        public string Fge { get; set; }
        public string CodigoEspecial { get; set; }
        public string Descricao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string OrgaoStamp { get; set; }

        public virtual Orgao OrgaoStampNavigation { get; set; }
    }
}

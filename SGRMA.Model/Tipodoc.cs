using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Tipodoc
    {
        public decimal Codtipdoc { get; set; }
        public string Descricao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
    }
}

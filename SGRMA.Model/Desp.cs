using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Desp
    {
        public decimal Coddesp { get; set; }
        public string Despchave { get; set; }
        public string Descricao { get; set; }
        public string Classif { get; set; }
        public string Qcriou { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public DateTime Qcdatahora { get; set; }
    }
}

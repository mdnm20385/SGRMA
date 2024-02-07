using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Testm
    {
        public decimal Codtestm { get; set; }
        public string Testmchave { get; set; }
        public string Numdoc { get; set; }
        public string Nome { get; set; }
        public string Tipodoc { get; set; }
        public string Localemis { get; set; }
        public DateTime Dataemis { get; set; }
        public DateTime Datavalid { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
    }
}

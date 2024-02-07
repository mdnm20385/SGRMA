using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Nivel
    {
        public decimal Codnivel { get; set; }
        public string Descricao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string Nivelchave { get; set; }
    }
}

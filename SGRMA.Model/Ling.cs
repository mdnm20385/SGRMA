using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Ling
    {
        public decimal Codling { get; set; }
        public string Lingchave { get; set; }
        public string Fala { get; set; }
        public string Escr { get; set; }
        public string Leit { get; set; }
        public string Lingnome { get; set; }
        public string Compreen { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }

        public virtual Mancebo LingchaveNavigation { get; set; }
    }
}

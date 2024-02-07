using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Mancfam
    {
        public string Nome { get; set; }
        public string Grau { get; set; }
        public string Morada { get; set; }
        public string Prov { get; set; }
        public decimal Codprov { get; set; }
        public string Dist { get; set; }
        public decimal Coddist { get; set; }
        public string Pad { get; set; }
        public decimal Codpad { get; set; }
        public string Ncasa { get; set; }
        public string Contacto { get; set; }
        public string Mancchave { get; set; }
        public string Mancfamchave { get; set; }
        public bool Contact { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
    }
}

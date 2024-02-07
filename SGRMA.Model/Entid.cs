using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Entid
    {
        public decimal Codentid { get; set; }
        public string Tipo { get; set; }
        public string Nome { get; set; }
        public string Funcao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
    }
}

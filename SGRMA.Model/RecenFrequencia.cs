using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class RecenFrequencia
    {
        public string RecenFrequenciaStamp { get; set; }
        public string Nome { get; set; }
        public string Documento { get; set; }
        public string Numdoc { get; set; }
        public string Cprm { get; set; }
        public string Ano { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Recenchave { get; set; }
    }
}

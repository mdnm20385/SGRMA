using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Contacto
    {
        public decimal Codcontacto { get; set; }
        public string Contchave { get; set; }
        public string Descricao { get; set; }
        public string Tipocontacto { get; set; }
        public byte[] Padrao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }

        public virtual Mancebo ContchaveNavigation { get; set; }
    }
}

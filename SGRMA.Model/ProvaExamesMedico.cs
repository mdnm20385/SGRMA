using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class ProvaExamesMedico
    {
        public string ProvaExamesMedicoschave { get; set; }
        public string Caminho { get; set; }
        public byte[] Documento { get; set; }
        public DateTime? Qcdata { get; set; }
        public DateTime? Qadata { get; set; }
        public string Picschave { get; set; }

        public virtual Pic PicschaveNavigation { get; set; }
    }
}

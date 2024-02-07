using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Documentofirm
    {
        public string Docfirmchave { get; set; }
        public string Caminho { get; set; }
        public byte[] Firm { get; set; }
        public DateTime? Qcdata { get; set; }
        public DateTime? Qadata { get; set; }
        public string Mancchave { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
    }
}

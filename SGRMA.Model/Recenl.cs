using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Recenl
    {
        public string Recenlchave { get; set; }
        public string Recenchave { get; set; }
        public string Contrato { get; set; }
        public string Local { get; set; }
        public DateTime? Datassin { get; set; }

        public virtual Recen RecenchaveNavigation { get; set; }
    }
}

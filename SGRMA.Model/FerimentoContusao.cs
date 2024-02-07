using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class FerimentoContusao
    {
        public string FerimentoContusaoStamp { get; set; }
        public string DescricaoFerrimento { get; set; }
        public string AntigoCombatenteStamp { get; set; }

        public virtual AntigoCombatente AntigoCombatenteStampNavigation { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Pad
    {
        public Pad()
        {
            Localids = new HashSet<Localid>();
        }

        public decimal Codpad { get; set; }
        public decimal Coddist { get; set; }
        public string Pad1 { get; set; }
        public string Distchave { get; set; }
        public string Padchave { get; set; }

        public virtual Dist DistchaveNavigation { get; set; }
        public virtual ICollection<Localid> Localids { get; set; }
    }
}

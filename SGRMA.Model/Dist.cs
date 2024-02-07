using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Dist
    {
        public Dist()
        {
            Pads = new HashSet<Pad>();
        }

        public decimal Coddist { get; set; }
        public string Distchave { get; set; }
        public string Descricao { get; set; }
        public string Provchave { get; set; }
        public decimal Codprov { get; set; }

        public virtual Prov ProvchaveNavigation { get; set; }
        public virtual ICollection<Pad> Pads { get; set; }
    }
}

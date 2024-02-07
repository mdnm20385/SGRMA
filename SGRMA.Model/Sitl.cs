using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Sitl
    {
        public string Sitlchave { get; set; }
        public string Descricao { get; set; }
        public string Sitchave { get; set; }

        public virtual Sit SitchaveNavigation { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Desporto
    {
        public string Desportochave { get; set; }
        public long Descricao { get; set; }
        public string Obsevacao { get; set; }
        public string Mancchave { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
    }
}

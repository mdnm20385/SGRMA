using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Manclingua
    {
        public string Lingua { get; set; }
        public string Fala { get; set; }
        public string Leitura { get; set; }
        public string Escrita { get; set; }
        public string Comp { get; set; }
        public bool Materna { get; set; }
        public string Manclinguastamp { get; set; }
        public string Mancchave { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class AntigoCombLingua
    {
        public string AntigoCombLinguaStamp { get; set; }
        public string Lingua { get; set; }
        public string Fala { get; set; }
        public string Leitura { get; set; }
        public string Escrita { get; set; }
        public string Comp { get; set; }
        public string Materna { get; set; }
        public string AntigoCombatenteStamp { get; set; }

        public virtual AntigoCombatente AntigoCombatenteStampNavigation { get; set; }
    }
}

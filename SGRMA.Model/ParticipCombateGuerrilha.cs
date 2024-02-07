using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class ParticipCombateGuerrilha
    {
        public string ParticipCombateGuerrilhaStamp { get; set; }
        public string DescricaoPartcipCombGuerrilha { get; set; }
        public string AntigoCombatenteStamp { get; set; }

        public virtual AntigoCombatente AntigoCombatenteStampNavigation { get; set; }
    }
}

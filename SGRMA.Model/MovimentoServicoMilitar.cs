using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class MovimentoServicoMilitar
    {
        public string MovimentoServicoMilitarStamp { get; set; }
        public string UnidadMilResponsabilidade { get; set; }
        public DateTime ApartirDe { get; set; }
        public DateTime Ate { get; set; }
        public string AntigoCombatenteStamp { get; set; }

        public virtual AntigoCombatente AntigoCombatenteStampNavigation { get; set; }
    }
}

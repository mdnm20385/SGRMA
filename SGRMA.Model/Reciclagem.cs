using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Reciclagem
    {
        public string ReciclagemStamp { get; set; }
        public string Ano { get; set; }
        public string UnidadeMilitar { get; set; }
        public string CargoMilitar { get; set; }
        public string NrEspecialidadeMilitar { get; set; }
        public string AntigoCombatenteStamp { get; set; }

        public virtual AntigoCombatente AntigoCombatenteStampNavigation { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Orient
    {
        public string Orientchave { get; set; }
        public string Orientacao { get; set; }
        public string AreaUtiliz { get; set; }
        public string ResultadClassific { get; set; }
        public DateTime? DataprovComp { get; set; }
        public string EspcialdadOrient { get; set; }
        public string EspPossEspecialdad { get; set; }
        public string EspPossEscalao { get; set; }
        public string UnidadPref { get; set; }
        public string EspecialdadPrefer { get; set; }
        public string TurnoIncorp { get; set; }
        public string RamsForcArmad { get; set; }
        public string ForcEspec { get; set; }
        public string ReEntrevJustContIndc { get; set; }
        public string CodOfOrient { get; set; }
        public string NomeOfOrient { get; set; }
        public string Picschave { get; set; }
        public string Cprm { get; set; }
        public string EspPossEspecialdadUm { get; set; }
        public string EspPossEspecialdadDois { get; set; }
        public string EspPossEscalaoUm { get; set; }
        public string EspPossEscalaoDois { get; set; }

        public virtual Pic PicschaveNavigation { get; set; }
    }
}

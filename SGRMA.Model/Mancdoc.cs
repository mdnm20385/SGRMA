using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Mancdoc
    {
        public decimal Coddoc { get; set; }
        public string Mancchave { get; set; }
        public string Tipodoc { get; set; }
        public string Descricao { get; set; }
        public string Numdoc { get; set; }
        public DateTime Dataemis { get; set; }
        public DateTime Datavalid { get; set; }
        public string Localemis { get; set; }
        public string Classe { get; set; }
        public string Mancdocchave { get; set; }
        public bool? TipoCartaConducao { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
    }
}

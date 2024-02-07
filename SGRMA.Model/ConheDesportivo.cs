using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class ConheDesportivo
    {
        public string ConheDesportivochave { get; set; }
        public string NomeDesporto { get; set; }
        public string Instituicao { get; set; }
        public DateTime? Datainicio { get; set; }
        public string Datafim { get; set; }
        public string Mancchave { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
    }
}

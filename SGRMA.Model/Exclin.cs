using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Exclin
    {
        public decimal Codexclin { get; set; }
        public string Exclinchave { get; set; }
        public string Descricao { get; set; }
        public string Medico { get; set; }
        public DateTime Conshosp { get; set; }
        public string Propresinspmed { get; set; }
        public decimal Proparut { get; set; }
        public string Cotmed { get; set; }

        public virtual Pic ExclinchaveNavigation { get; set; }
    }
}

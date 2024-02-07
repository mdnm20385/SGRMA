using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Sit
    {
        public Sit()
        {
            Sitls = new HashSet<Sitl>();
        }

        public decimal Codsit { get; set; }
        public string Descricao { get; set; }
        public string Sitchave { get; set; }
        public decimal Tabela { get; set; }

        public virtual ICollection<Sitl> Sitls { get; set; }
    }
}

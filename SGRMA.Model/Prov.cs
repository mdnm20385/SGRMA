using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Prov
    {
        public Prov()
        {
            Dists = new HashSet<Dist>();
        }

        public decimal Codprov { get; set; }
        public string Provchave { get; set; }
        public string Descricao { get; set; }
        public string Paiseschave { get; set; }

        public virtual Cprm Cprm { get; set; }
        public virtual ICollection<Dist> Dists { get; set; }
    }
}

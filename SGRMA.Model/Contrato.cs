using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Contrato
    {
        public string Contractochave { get; set; }
        public string Nomecontrato { get; set; }
        public string LocalRealizacao { get; set; }
        public DateTime DataAssinatura { get; set; }
        public string Recenchave { get; set; }

        public virtual Recen RecenchaveNavigation { get; set; }
    }
}

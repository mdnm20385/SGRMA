using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Empmodulo
    {
        public decimal Codigo { get; set; }
        public string Empmodulochave { get; set; }
        public string Sigla { get; set; }
        public string Descricao { get; set; }
        public string Userchave { get; set; }

        public virtual Usuar UserchaveNavigation { get; set; }
    }
}

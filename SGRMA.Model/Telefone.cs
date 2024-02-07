using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Telefone
    {
        public string Telefonechave { get; set; }
        public string Numerotelefone { get; set; }
        public string Userchave { get; set; }

        public virtual Usuar UserchaveNavigation { get; set; }
    }
}

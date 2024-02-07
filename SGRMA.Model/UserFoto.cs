using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class UserFoto
    {
        public string UserFotoChave { get; set; }
        public byte[] Foto { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string Userchave { get; set; }

        public virtual Usuar UserchaveNavigation { get; set; }
    }
}

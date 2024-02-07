using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Email
    {
        public string Emailchave { get; set; }
        public string Emailendereco { get; set; }
        public string Userchave { get; set; }

        public virtual Usuar UserchaveNavigation { get; set; }
    }
}

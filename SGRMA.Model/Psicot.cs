using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Psicot
    {
        public string Codpsic { get; set; }
        public string Psicotchave { get; set; }
        public string Sinc { get; set; }
        public string Dit { get; set; }
        public string Prenpsic { get; set; }
        public string Aritm { get; set; }
        public string Calig { get; set; }
        public DateTime? DataReal { get; set; }
        public string Picschave { get; set; }
        public string NomeControlador { get; set; }
        public string ProvRealizacao { get; set; }
        public string DistRealizacao { get; set; }
        public string Cprm { get; set; }

        public virtual Pic PicschaveNavigation { get; set; }
    }
}

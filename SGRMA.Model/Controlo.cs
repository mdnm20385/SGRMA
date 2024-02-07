using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace SGRMA.Model
{
    public partial class Controlo
    {
        public string Controlochave { get; set; }
        public decimal Codcontrolo { get; set; }
        public string Login { get; set; }
        public DateTime Data { get; set; }
        public string Formulario { get; set; }
        public string Obsevacao { get; set; }
        public string Userchave { get; set; }

        public virtual Usuar UserchaveNavigation { get; set; }
        [NotMapped]
        public int Contador { get; set; }

        [NotMapped]
        public string Dat { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Formac
    {
        public decimal Codformac { get; set; }
        public string Formacchave { get; set; }
        public string Curso { get; set; }
        public DateTime Datainic { get; set; }
        public DateTime Datafim { get; set; }
        public string Nivel { get; set; }
        public string Instit { get; set; }
        public string Paisformac { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string Mancchave { get; set; }
        public int Duracao { get; set; }
        public string Anofomacao { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
    }
}

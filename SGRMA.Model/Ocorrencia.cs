using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Ocorrencia
    {
        public string Ocorrenciaschave { get; set; }
        public long Nim { get; set; }
        public string Descricao { get; set; }
        public DateTime Datainicio { get; set; }
        public DateTime Datafim { get; set; }
        public string Obsevacao { get; set; }
        public byte[] Doc { get; set; }
        public int Tipo { get; set; }
        public string Mancchave { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
    }
}

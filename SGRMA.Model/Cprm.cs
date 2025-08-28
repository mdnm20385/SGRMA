using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace SGRMA.Model
{
    public partial class Cprm
    {
        public decimal Codcprm { get; set; }
        public string Provchave { get; set; }
        public string Descricao { get; set; }
        public string Localizacao { get; set; }
        public string Telefax { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        [Column("nr_rua_avenida")]
        public string NrRuaAvenida { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }

        public virtual Prov ProvchaveNavigation { get; set; }
    }
}

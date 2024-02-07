using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class ControloUserFormulario
    {
        public decimal CodControloUserFormulario { get; set; }
        public string ControloUserFormularioStamp { get; set; }
        public string NomeUser { get; set; }
        public string Cprm { get; set; }
        public string DescricaoFormulario { get; set; }
        public string NomeFormulario { get; set; }
        public string TextFormulario { get; set; }
        public string InicioFormulario { get; set; }
        public string FechoFormulario { get; set; }
        public string HoraEntrada { get; set; }
        public string HoraSaida { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string ComputerName { get; set; }
        public bool? ContaStatus { get; set; }
        public string Userchave { get; set; }

        public virtual Usuar UserchaveNavigation { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Acesso
    {
        public string Acessosstamp { get; set; }
        public string Descricao { get; set; }
        public bool Ver { get; set; }
        public bool Intro { get; set; }
        public bool Altera { get; set; }
        public bool Apaga { get; set; }
        public bool Cancela { get; set; }
        public bool Imprimir { get; set; }
        public bool Superv { get; set; }
        public bool Ctrldel { get; set; }
        public bool Ctrlalter { get; set; }
        public decimal CodMaincurso { get; set; }
        public string Ecran { get; set; }
        public decimal Tipo { get; set; }
        public decimal Numinterno { get; set; }
        public decimal Nordem { get; set; }
        public string Sigla { get; set; }
        public decimal Pacote { get; set; }
        public bool Status { get; set; }
        public string Userchave { get; set; }

        public virtual Usuar UserchaveNavigation { get; set; }
    }
}

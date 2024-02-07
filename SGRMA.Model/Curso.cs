using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Curso
    {
        public decimal Codigo { get; set; }
        public string Descricao { get; set; }
        public string Cursochave { get; set; }
        public bool Militar { get; set; }
    }
}

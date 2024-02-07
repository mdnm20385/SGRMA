using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Pessoa
    {
        public decimal CodigoPessoa { get; set; }
        public string NomePessoa { get; set; }
        public string Sexo { get; set; }
        public int? Idade { get; set; }
        public string ChavePessoa { get; set; }
    }
}

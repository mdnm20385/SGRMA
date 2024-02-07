using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Paise
    {
        public string Paiseschave { get; set; }
        public string Codigo { get; set; }
        public string Descricao { get; set; }
        public string Nacional { get; set; }
        public bool Defeito { get; set; }
    }
}

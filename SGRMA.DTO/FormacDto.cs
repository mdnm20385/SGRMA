using System;

namespace SGRMA.DTO
{
    public class FormacDto
    {
        public decimal Codformac { get; set; }
        public string Formacchave { get; set; }
        public string Curso { get; set; }
        public string Datainic { get; set; }
        public string Datafim { get; set; }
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

        ///
        ///
        public string Cursochave { get; set; }
        public string Unidchave { get; set; }
        public string Nivelchave { get; set; }
        public string Paiseschave { get; set; }
        public string Anofomacaochave { get; set; }
    }
}

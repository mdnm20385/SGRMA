using System;

namespace SGRMA.DTO
{
    public class ManceboConvocacaoDto
    {
        public string Prprov { get; set; }
        public string Recprovchave { get; set; }
        public decimal Codprprov { get; set; }
        public string Prdist { get; set; }
        public string Recdistchave { get; set; }
        public decimal Codprdist { get; set; }
        public string Prpadm { get; set; }
        public string Recpadchave { get; set; }
        public decimal Codprpadm { get; set; }
        public string Prlocalid { get; set; }
        public string Reclocalidchave { get; set; }
        public decimal Codprlocalid { get; set; }
        public string Sexo { get; set; }
        public bool AmbosSexos { get; set; }
        public DateTime DataNascInicio { get; set; }
        public DateTime DataNascFim { get; set; }
        public bool IntervaloAnos { get; set; }
        public string NivelAcademico { get; set; }
        public string Curso { get; set; }
    }
}

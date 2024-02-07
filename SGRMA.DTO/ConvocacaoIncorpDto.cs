using System;

namespace SGRMA.DTO
{
    public class ConvocacaoIncorpDto
    {
        public int Masculino { get; set; }
        public int Feminino { get; set; }
        public string Cprm { get; set; }
        public string Prprov { get; set; }
        public string Prdist { get; set; }
        public string Prpadm { get; set; }
        public string Prlocalid { get; set; }
        public DateTime DataNascInicio { get; set; }
        public DateTime DataNascFim { get; set; }
        public bool IntervaloAnos { get; set; }
        public string NivelAcademico { get; set; }
        public string Especialidade { get; set; }
        public DateTime DataRealizPcsInicio { get; set; }
        public DateTime DataRealizPcsFim { get; set; }
        public bool IntervaloData { get; set; }
        public string NrMasculinoIntroduzir { get; set; }
        public string NrFemininoIntroduzir { get; set; }
    }
}

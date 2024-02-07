using System;

namespace SGRMA.DTO
{
    public class RelatorioDto
    {
        public string RelatorioStamp { get; set; }
        public string Edital { get; set; }
        public byte[] ReportValue { get; set; }
        public int Contador { get; set; }
        public bool Imprimir { get; set; }
        public string Condicao { get; set; }
        public string ReportName { get; set; }
        public string Prov { get; set; }
        public string Dist { get; set; }
        public string Pad { get; set; }
        public string Delegado { get; set; }
        public string SexoDelegado { get; set; }
        public string SexoMancebo { get; set; }
        public string DataApresInicio { get; set; }
        public string DataApresFim { get; set; }
        public string DataIncorpInicio { get; set; }
        public string DataIncorpFim { get; set; }
        public string Turno { get; set; }
        public DateTime DataActual { get; set; }
    }
}

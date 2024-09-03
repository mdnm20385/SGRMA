using System;

namespace SGRMA.DTO
{
    public class ControloUserSistemaDto
    {
        public string ControloUserSistemaStamp { get; set; }
        public int Codigo { get; set; }
        public DateTime DataInicioDefault { get; set; }
        public DateTime DataInicio { get; set; }
        public string HoraInicio { get; set; }
        public DateTime DataFimDefault { get; set; }
        public DateTime DataFim { get; set; }
        public string HoraFim { get; set; }
        public bool? Activo { get; set; }
        public string Descricao { get; set; }
        public int ContadorEntrada { get; set; }
        public int ContadorSaida { get; set; }
        public string Userchave { get; set; }
    }
}

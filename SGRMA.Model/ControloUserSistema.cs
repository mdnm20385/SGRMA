using System;

namespace SGRMA.Model
{
    public partial class ControloUserSistema
    {
        public string ControloUserSistemaStamp { get; set; } = null!;
        public int Codigo { get; set; }
        public DateTime DataInicioDefault { get; set; }
        public DateTime DataInicio { get; set; }
        public string HoraInicio { get; set; } = null!;
        public DateTime DataFimDefault { get; set; }
        public DateTime DataFim { get; set; }
        public string HoraFim { get; set; } = null!;
        public bool? Activo { get; set; }
        public string Descricao { get; set; } = null!;
        public int ContadorEntrada { get; set; }
        public int ContadorSaida { get; set; }
        public string Userchave { get; set; } = null!;

        public virtual Usuar UserchaveNavigation { get; set; } = null!;
    }
}

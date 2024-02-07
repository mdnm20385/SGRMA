using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class AntigoCombatente
    {
        public AntigoCombatente()
        {
            AntigoCombLinguas = new HashSet<AntigoCombLingua>();
            FerimentoContusaos = new HashSet<FerimentoContusao>();
            MovimentoServicoMilitars = new HashSet<MovimentoServicoMilitar>();
            ParticipCombateGuerrilhas = new HashSet<ParticipCombateGuerrilha>();
            Reciclagems = new HashSet<Reciclagem>();
        }

        public decimal CodCombatente { get; set; }
        public string AntigoCombatenteStamp { get; set; }
        public string Nome { get; set; }
        public string NrCartao { get; set; }
        public string Orgao { get; set; }
        public string Unidade { get; set; }
        public string Especialidade { get; set; }
        public string Patente { get; set; }
        public string ProcedenciaSocial { get; set; }
        public DateTime DataJuramentoBandeira { get; set; }
        public string EnderecoFamiliar { get; set; }
        public string Cprm { get; set; }
        public string ProvRec { get; set; }
        public DateTime DataNasc { get; set; }
        public string Sexo { get; set; }
        public string EstadoCivil { get; set; }
        public string NivelAcademico { get; set; }
        public DateTime DataIncorp { get; set; }
        public DateTime DataPassagemDisponibilidade { get; set; }
        public string Arma { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }

        public virtual ICollection<AntigoCombLingua> AntigoCombLinguas { get; set; }
        public virtual ICollection<FerimentoContusao> FerimentoContusaos { get; set; }
        public virtual ICollection<MovimentoServicoMilitar> MovimentoServicoMilitars { get; set; }
        public virtual ICollection<ParticipCombateGuerrilha> ParticipCombateGuerrilhas { get; set; }
        public virtual ICollection<Reciclagem> Reciclagems { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Pic
    {
        public Pic()
        {
            ExmeMedicAuxes = new HashSet<ExmeMedicAux>();
            Junta = new HashSet<Junta>();
            Orients = new HashSet<Orient>();
            ProvaExamesMedicos = new HashSet<ProvaExamesMedico>();
            ProvaOrientacos = new HashSet<ProvaOrientaco>();
            Provas = new HashSet<Prova>();
            Psicots = new HashSet<Psicot>();
        }

        public string Codpics { get; set; }
        public string Picschave { get; set; }
        public string Cprm { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string Mancchave { get; set; }
        public long Nim { get; set; }
        public string Nome { get; set; }
        public bool Centro { get; set; }
        public string TipoConvocacao { get; set; }
        public DateTime Datapres { get; set; }
        public bool PassouPcs { get; set; }
        public string Prprov { get; set; }
        public decimal Codprprov { get; set; }
        public string Prdist { get; set; }
        public decimal Codprdist { get; set; }
        public string Prpadm { get; set; }
        public decimal Codprpadm { get; set; }
        public string Prlocalid { get; set; }
        public decimal Codprlocalid { get; set; }
        public string Especialdad { get; set; }

        public virtual Mancebo MancchaveNavigation { get; set; }
        public virtual Exclin Exclin { get; set; }
        public virtual ICollection<ExmeMedicAux> ExmeMedicAuxes { get; set; }
        public virtual ICollection<Junta> Junta { get; set; }
        public virtual ICollection<Orient> Orients { get; set; }
        public virtual ICollection<Psicot> Psicots { get; set; }


        public virtual ICollection<ProvaExamesMedico> ProvaExamesMedicos { get; set; }
        public virtual ICollection<ProvaOrientaco> ProvaOrientacos { get; set; }
        public virtual ICollection<Prova> Provas { get; set; }
    }
}

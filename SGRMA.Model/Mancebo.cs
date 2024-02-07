using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Mancebo
    {
        public Mancebo()
        {
            ConheDesportivos = new HashSet<ConheDesportivo>();
            ConheTecnicos = new HashSet<ConheTecnico>();
            Desportos = new HashSet<Desporto>();
            Documentofirms = new HashSet<Documentofirm>();
            Formacs = new HashSet<Formac>();
            Mancdocs = new HashSet<Mancdoc>();
            Mancfams = new HashSet<Mancfam>();
            Manclinguas = new HashSet<Manclingua>();
            Ocorrencia = new HashSet<Ocorrencia>();
            Pics = new HashSet<Pic>();
        }

        public decimal Codmanc { get; set; }
        public string Mancchave { get; set; }
        public string Cprm { get; set; }
        public string Nome { get; set; }
        public string Sexo { get; set; }
        public string Altura { get; set; }
        public string Estcivil { get; set; }
        public decimal Peso { get; set; }
        public string Pai { get; set; }
        public string Mae { get; set; }
        public decimal Filhos { get; set; }
        public string Calcado { get; set; }
        public long Nim { get; set; }
        public decimal Idadincorp { get; set; }
        public bool Volunt { get; set; }
        public DateTime Anoincorp { get; set; }
        public decimal Encfamil { get; set; }
        public string Tipconvoc { get; set; }
        public decimal Obsidade { get; set; }
        public DateTime Datanasc { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string Recens { get; set; }
        public string Mpais { get; set; }
        public decimal Codmpais { get; set; }
        public string Mprov { get; set; }
        public decimal Codmprov { get; set; }
        public string Mdist { get; set; }
        public decimal Codmdist { get; set; }
        public string Mpadm { get; set; }
        public decimal Codmpadm { get; set; }
        public string Mlocalid { get; set; }
        public decimal Codmlocalid { get; set; }
        public string Npais { get; set; }
        public decimal Codnpais { get; set; }
        public string Nprov { get; set; }
        public decimal Codnprov { get; set; }
        public string Ndist { get; set; }
        public decimal Codndist { get; set; }
        public string Npadm { get; set; }
        public decimal Codnpadm { get; set; }
        public string Nlocalid { get; set; }
        public decimal Codnlocalid { get; set; }
        public string Prpais { get; set; }
        public decimal Codprpais { get; set; }
        public string Prprov { get; set; }
        public decimal Codprprov { get; set; }
        public string Prdist { get; set; }
        public decimal Codprdist { get; set; }
        public string Prpadm { get; set; }
        public decimal Codprpadm { get; set; }
        public string Prlocalid { get; set; }
        public decimal Codprlocalid { get; set; }
        public string Gruposang { get; set; }
        public string Morada { get; set; }
        public string Morquart { get; set; }
        public string Morncasa { get; set; }
        public string Pais { get; set; }
        public string Nacional { get; set; }
        public string Nascpd { get; set; }
        public decimal? Codnpad { get; set; }
        public string Nasclocalid { get; set; }
        public string Nascquart { get; set; }
        public decimal? Telef { get; set; }
        public string Email { get; set; }
        public decimal? Telef2 { get; set; }
        public decimal? Nuit { get; set; }
        public string Situacao { get; set; }
        public decimal? Codsit { get; set; }
        public string Niveltec { get; set; }
        public decimal? Codnivel { get; set; }
        public string Conjugue { get; set; }
        public string Bi { get; set; }
        public string Talao { get; set; }
        public string CeduloPessoal { get; set; }
        public string Gsangue { get; set; }
        public byte[] FotoMacebo { get; set; }
        public string Turno { get; set; }
        public string Cibm { get; set; }
        public string Curso { get; set; }
        public string Codcprm { get; set; }
        public string Destino { get; set; }
        public decimal? Teste { get; set; }
        public string Opcaoanoincorporacao { get; set; }
        public string OrgaoStamp { get; set; }
        public string OrgaoDescricao { get; set; }
        public string UnidadeOrgaoStamp { get; set; }
        public string UnidadeDescricao { get; set; }
        public DateTime Anodesmobilizacao { get; set; }
        public string OrdemServico { get; set; }
        public string UnidadeSen { get; set; }
        public string Patente { get; set; }
        public string EspecialidadeMilitar { get; set; }
        public string Celula { get; set; }

        public virtual Contacto Contacto { get; set; }
        public virtual Ling Ling { get; set; }
        public virtual ICollection<ConheDesportivo> ConheDesportivos { get; set; }
        public virtual ICollection<ConheTecnico> ConheTecnicos { get; set; }
        public virtual ICollection<Desporto> Desportos { get; set; }
        public virtual ICollection<Documentofirm> Documentofirms { get; set; }
        public virtual ICollection<Formac> Formacs { get; set; }
        public virtual ICollection<Mancdoc> Mancdocs { get; set; }
        public virtual ICollection<Mancfam> Mancfams { get; set; }
        public virtual ICollection<Manclingua> Manclinguas { get; set; }
        public virtual ICollection<Ocorrencia> Ocorrencia { get; set; }
        public virtual ICollection<Pic> Pics { get; set; }

        
    }
}

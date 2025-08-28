using System;
using System.Collections.Generic;

namespace SGRMA.DTO
{
    public class RecenDto
    {
        
        public string Recenchave { get; set; }
        public decimal No { get; set; }
        public string Nome { get; set; }
        public string Morada { get; set; }
        public decimal Codmprov { get; set; }
        public string Morprov { get; set; }
        public decimal Codmdist { get; set; }
        public string Mordist { get; set; }
        public decimal Codmpad { get; set; }
        public string Morpad { get; set; }
        public string Morlocalidade { get; set; }
        public decimal Codnprov { get; set; }
        public string Nascprov { get; set; }
        public string Telef { get; set; }
        public string Nuit { get; set; }
        public string Documento { get; set; }
        public string Numdoc { get; set; }
        public string Nivel { get; set; }
        public decimal Codnivel { get; set; }
        public string Sexo { get; set; }
        public DateTime Datanasc { get; set; }
        public string Cprm { get; set; }
        public string Patente { get; set; }
        public string Funcao { get; set; }
        public bool Tipo { get; set; }
        public bool Militar { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public bool ActivarDesactivar { get; set; }
        public string Datanascimento { get; set; }
        public string Idade { get; set; }
        public List<ContratoDto>? Contrato { get; set; }
        public string Provchave { get; set; }
        public string Distchave { get; set; }
        public string Padchave { get; set; }
        public string Localidchave { get; set; }
        public string ProvchaveCprm { get; set; }
        public string Nascprovchave { get; set; }
        public string Docchave { get; set; }
        public string Nivelchave { get; set; }
        public string Patentechave { get; set; }
        public string Funcaochave { get; set; }
        public DateTime DataAssinatura { get; set; }
    }
}

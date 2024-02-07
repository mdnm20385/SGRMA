using System;

namespace SGRMA.DTO
{
    public class MancdocDto
    {
        public decimal Coddoc { get; set; }
        public string Mancchave { get; set; }
        public string Tipodoc { get; set; }
        public string Descricao { get; set; }
        public string Numdoc { get; set; }
        public string Dataemis { get; set; }
        public string Datavalid { get; set; }
        public string Localemis { get; set; }
        public string Classe { get; set; }
        public string Mancdocchave { get; set; }
        public bool? TipoCartaConducao { get; set; }

        public string Docchave { get; set; }
    }
}

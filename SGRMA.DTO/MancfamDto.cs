namespace SGRMA.DTO
{
    public class MancfamDto
    {
        public string Nome { get; set; }
        public string Grau { get; set; }
        public string Morada { get; set; }
        public string Prov { get; set; }
        public decimal Codprov { get; set; }
        public string Dist { get; set; }
        public decimal Coddist { get; set; }
        public string Pad { get; set; }
        public decimal Codpad { get; set; }
        public string Ncasa { get; set; }
        public string Contacto { get; set; }
        public string Mancchave { get; set; }
        public string Mancfamchave { get; set; }
        public bool Contact { get; set; }

        //
        public string Grauchave { get; set; }
        public string Provfamchave { get; set; }
        public string Distfamchave { get; set; }
        public string Padfamchave { get; set; }
    }
}

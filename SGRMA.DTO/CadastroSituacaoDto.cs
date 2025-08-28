using System;

namespace SGRMA.DTO
{
    public class CadastroSituacaoDto
    {
        public string Nim { get; set; }
        public string Nome { get; set; }
        public string SituacaoRec { get; set; }
        public string SituacaoClass { get; set; }
        public string SituacaoDist { get; set; }
        public string SituacaoRt { get; set; }
        public DateTime? DataSituacaoRec { get; set; }
        public DateTime? DatasituacaoClass { get; set; }
        public DateTime? DatasituacaoDist { get; set; }
        public DateTime? DatasituacaoRt { get; set; }
    }
}

using System;

namespace SGRMA.Api.Reports.DevReport.Desmobilizado
{
    public class ManceboDesmobilizado
    {
        public long Nim { get; set; }
        public string Nome { get; set; }
        public string Sexo { get; set; }
        public string Cprm { get; set; }
        public string Prprov { get; set; }
        public string Prdist { get; set; }
        public string Prpadm { get; set; }
        public string Prlocalid { get; set; }
        public string Situacao { get; set; }
        public string OrgaoDescricao { get; set; }
        public string UnidadeDescricao { get; set; }
        public string OrdemServico { get; set; }
        public DateTime AnodesmobilizacaoInicio { get; set; }
        public DateTime AnodesmobilizacaoFim { get; set; }
    }
}

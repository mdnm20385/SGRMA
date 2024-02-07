using System;

namespace SGRMA.DTO
{
    public class CadastroDto
    {
        public int Id { get; set; }
        public int Nim { get; set; }
        public short Anorecenseamento { get; set; }
        public short CodigoCprm { get; set; }
        public short CodigopostoadministrativoCprm { get; set; }
        public short CodigoconselhomunicipaCprm { get; set; }
        public int Numeroordem { get; set; }
        public string Nome { get; set; }
        public short Codigopostoadministrativonaturalidade { get; set; }
        public short Codigoconselhomunicipalnaturalidade { get; set; }
        public short Codigopostoconsularnaturalidade { get; set; }
        public short Codigopaisnaturalidade { get; set; }
        public DateTime Datanascimento { get; set; }
        public string Sexo { get; set; }
        public string Identificacao { get; set; }
        public DateTime Dataemissao { get; set; }
        public string Arquivo { get; set; }
        public string Nomepai { get; set; }
        public string Nomemae { get; set; }
        public int Codigopostoadministrativopai { get; set; }
        public int Codigoconselhomunicipalpai { get; set; }
        public int Codigopostoadministrativomae { get; set; }
        public short Codigoconselhomunicipalmae { get; set; }
        public string Endereco { get; set; }
        public string Caixapostal { get; set; }
        public string Localidade { get; set; }
        public short Codigopostoadministrativoresidencia { get; set; }
        public short Codigoconselhomuniciparesidencia { get; set; }
        public short Codigopostoconsularresidencia { get; set; }
        public short Codigopaisresidencia { get; set; }
        public short Codigoconselhomunicipalestrangeirorecenseamento { get; set; }
        public short Codigopostoadministrativoestrangeirorecenseamento { get; set; }
        public short Codigohabilitacao { get; set; }
        public short Escolaridade { get; set; }
        public int Codigoprofissao { get; set; }
        public short Opcao { get; set; }
        public short Codigoadiamento { get; set; }
        public short AnoFirm { get; set; }
        public short Anoincorporacao { get; set; }
        public DateTime DatasituacaoRec { get; set; }
        public int SituacaoRec { get; set; }
        public DateTime DatasituacaoClass { get; set; }
        public int SituacaoClass { get; set; }
        public DateTime DatasituacaoDist { get; set; }
        public int SituacaoDist { get; set; }
        public DateTime DatasituacaoRt { get; set; }
        public int SituacaoRt { get; set; }
        public short AdiamentoPcs { get; set; }
        public short AdiamentoInc { get; set; }
        public short Codigofase { get; set; }
        public DateTime DataPcs { get; set; }
        public string Regiao { get; set; }
        public byte UserId { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGRMA.Model.AntigoSistema
{
    public class Cadastro
    {
        public int Id { get; set; }
        public int Nim { get; set; }
        public int Anorecenseamento { get; set; }
        public int CodigoCprm { get; set; }
        public int CodigopostoadministrativoCprm { get; set; }
        public int CodigoconselhomunicipaCprm { get; set; }
        public int Numeroordem { get; set; }
        public string Nome { get; set; }
        public int Codigopostoadministrativonaturalidade { get; set; }
        public int Codigoconselhomunicipalnaturalidade { get; set; }
        public int Codigopostoconsularnaturalidade { get; set; }
        public int Codigopaisnaturalidade { get; set; }
        public DateTime? Datanascimento { get; set; }
        public string Sexo { get; set; }
        public string Identificacao { get; set; }
        public DateTime Dataemissao { get; set; }
        public string Arquivo { get; set; }
        public string Nomepai { get; set; }
        public string Nomemae { get; set; }
        public int Codigopostoadministrativopai { get; set; }
        public int Codigoconselhomunicipalpai { get; set; }
        public int Codigopostoadministrativomae { get; set; }
        public int Codigoconselhomunicipalmae { get; set; }
        public string Endereco { get; set; }
        public string Caixapostal { get; set; }
        public string Localidade { get; set; }
        public int Codigopostoadministrativoresidencia { get; set; }
        public int Codigoconselhomuniciparesidencia { get; set; }
        public int Codigopostoconsularresidencia { get; set; }
        public int Codigopaisresidencia { get; set; }
        public int Codigoconselhomunicipalestrangeirorecenseamento { get; set; }
        public int Codigopostoadministrativoestrangeirorecenseamento { get; set; }
        public int Codigohabilitacao { get; set; }
        public int Escolaridade { get; set; }
        public int Codigoprofissao { get; set; }
        public int Opcao { get; set; }
        public int Codigoadiamento { get; set; }
        public int AnoFirm { get; set; }
        public int Anoincorporacao { get; set; }
        public DateTime? DatasituacaoRec { get; set; }
        public int? SituacaoRec { get; set; }
        public DateTime? DatasituacaoClass { get; set; }
        public int? SituacaoClass { get; set; }
        public DateTime? DatasituacaoDist { get; set; }
        public int? SituacaoDist { get; set; }
        public DateTime? DatasituacaoRt { get; set; }
        public int? SituacaoRt { get; set; }
        public int AdiamentoPcs { get; set; }
        public int AdiamentoInc { get; set; }
        public int Codigofase { get; set; }
        public DateTime DataPcs { get; set; }
        public string Regiao { get; set; }
        public byte UserId { get; set; }
    }
}

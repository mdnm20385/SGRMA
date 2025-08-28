using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;

namespace SGRMA.Api.Reports.DevReport.Declaracao
{
    public partial class RelatotioDeclaracaoRefratario : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatotioDeclaracaoRefratario()
        {
            InitializeComponent();
        }

        public void ImprimirDeclaracaoRefratario(string nim, string nome, string designacaoEntidade, string ano, string cprm, string destino, string numeroDeclaracao, string localizaCprm, string nomeDelegado, string declaracao, string sexo, string nivelAcademico, bool militar, string patente, string utilizadorCprm,string nomeUtlizador, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + utilizadorCprm.ToUpper();
               
                txtAoTitulo.Value = destino;
                txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização da " + utilizadorCprm;
                dataValido = "Maputo, aos " + GetMes();

            }
            else
            {
                if (utilizadorCprm == "Zambézia")
                {
                    txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                    txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DA " + utilizadorCprm.ToUpper();

                    txtAoTitulo.Value = destino;
                    txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização da " + utilizadorCprm;
                    dataValido = utilizadorCprm.ToUpper() + ", aos " + GetMes();
                }
                else
                {
                    txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DE " + utilizadorCprm.ToUpper();
                    txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DE " + utilizadorCprm.ToUpper();
                    
                    txtAoTitulo.Value = destino;
                    txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização de " + utilizadorCprm;
                    dataValido = utilizadorCprm.ToUpper() + ", aos " + GetMes();
                }

            }
            if (sexo == "Masculino")
            {
                txtSexoDelegado.Value = "O Delegado".Trim();
                txtGabineteDelegado.Value = "Gabinete do delegado".ToUpper();
            }
            else if (sexo == "Feminino")
            {
                txtSexoDelegado.Value = "A Delegada".Trim();
                txtGabineteDelegado.Value = "Gabinete da delegada".ToUpper();
            }
            txtNomeDelegado.Value = nomeDelegado;
            if (militar)
            {
                txtNivelAcademico.Value = "(" + patente + ")";
            }
            else
            {
                //txtNivelAcademico.Value = "(" + nivelAcademico + ")";
                if (nivelAcademico.Contains("Licencia"))
                {
                    if (sexo == "Masculino")
                    {
                        txtNivelAcademico.Value = "(Técnico Superior N1)";
                    }
                    else if (sexo == "Feminino")
                    {
                        txtNivelAcademico.Value = "(Técnica Superior N1)";
                    }
                }
            }
            
            txtDeclaracaoNo.Value = "Declaração nº ".ToUpper() + numeroDeclaracao;
            txtSituacao.Value = "não tem a Situação Militar Regularizada,";
            txtOriginal.Value = "90";
            txtAno.Value = ano;
            txtAoA.Value = designacaoEntidade;
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            xrPictureBox50anos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "logo.png");

            txtNome.Value = nome;
            txtCprmEndereco.Value = localizaCprm;
            txtDataImpressao.Value = dataValido.ToUpper();
            txtElabodadaNome.Value = nomeUtlizador;

        }

        private string GetMes()
        {
            var meses = new Dictionary<int, string>
            {
                { 1, "Janeiro" },
                { 2, "Fevereiro" },
                { 3, "Março" },
                { 4, "Abril" },
                { 5, "Maio" },
                { 6, "Junho" },
                { 7, "Julho" },
                { 8, "Agosto" },
                { 9, "Setembro" },
                { 10, "Outubro" },
                { 11, "Novembro" },
                { 12, "Dezembro" }
            };
            var data = DateTime.Now;
            return $"{data.Day} de {meses[data.Month]} de {data.Year}";
        }
    }
}

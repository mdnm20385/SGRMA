using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using DevExpress.CodeParser.Diagnostics;
using DevExpress.XtraRichEdit;
using Microsoft.AspNetCore.Hosting;

namespace SGRMA.Api.Reports.DevReport.Declaracao
{
    public partial class RelatotioDeclaracaoCompelido : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatotioDeclaracaoCompelido()
        {
            InitializeComponent();
        }

        public void ImprimirDeclaracaoCompelido(string nim, string nome, string designacaoEntidade, string ano,string cprm,string destino, string nrDeclaracao, string localizacao, string nomeDelegado, string declaracao, string sexo, string nivelAcademico,bool militar,string patente,string utilizadorCprm,string nomeUtlizador, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + utilizadorCprm.ToUpper();
                txtAoTitulo.Value = destino;
                txtCrm.Value = "Centro de Recrutamento e Mobilização da " + cprm;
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
            
            txtDeclaracaoNo.Value = "Declaração nº ".ToUpper() + nrDeclaracao;
            txtSituacao.Value = "não tem a Situação Militar Regularizada,";
            txtOriginal.Value = "90";
            txtAoA.Value = designacaoEntidade; 
            txtAno.Value = ano;
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            xrPictureBox50anos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "logo.png");
            if (cprm == "Cidade de Maputo")
            {
                txtCprmEndereco.Value = "Secretaria Geral Rua Samuel Dabula Nkumbula n° 19   Email  crmcm@tdm.co.mz   telefax n° 21418994  2018 Linha Verde 800123456 ";
            }
            
            var docServer1 = new RichEditDocumentServer();
            docServer1.Text = nome;
            docServer1.Document.DefaultCharacterProperties.FontSize = 16;
            docServer1.Document.DefaultCharacterProperties.ForeColor = Color.Red;
            txtNome.Value = nome;
            txtElabodadaNome.Value = nomeUtlizador;
            txtCprmEndereco.Value = localizacao;

            txtDataImpressao.Value = dataValido.ToUpper();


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

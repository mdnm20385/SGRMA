using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;

namespace SGRMA.Api.Reports.DevReport.Declaracao
{
    public partial class RelatotioDeclaracaoEmprego : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatotioDeclaracaoEmprego()
        {
            InitializeComponent();
        }

        public void ImprimirDeclaracaoEmprego(string nim, string nome, string designacaoEntidade, string ano, string cprm, string numeroDeclaracao, string localizaCprm, string nomeDelegado, string declaracao, string sexo, string nivelAcademico, string destino, bool militar, string patente, string nrDeclaracaoProvincial, string utilizadorCprm,string nomeUtlizador, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + utilizadorCprm.ToUpper();
                txtCrm.Value = "Centro de Recrutamento e Mobilização da " + utilizadorCprm;
                //dataValido = "Maputo, aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
                dataValido = "Maputo, aos " + GetMes();

            }
            else
            {
                if (utilizadorCprm == "Zambézia")
                {
                    txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                    txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DA " + utilizadorCprm.ToUpper();
                    txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização da " + utilizadorCprm;
                    //dataValido = utilizadorCprm.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
                    dataValido = utilizadorCprm.ToUpper() + ", aos " + GetMes();
                }
                else
                {
                    txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DE " + utilizadorCprm.ToUpper();
                    txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DE " + utilizadorCprm.ToUpper();
                    txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização de " + utilizadorCprm;
                    //dataValido = utilizadorCprm.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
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
            txtOriginal.Value = "90";
            txtAoA.Value = designacaoEntidade;
            txtNome.Value = nome;
            txtAoTitulo.Value = destino;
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
            
            txtDeclaracaoNo.Value = "Declaração nº ".ToUpper() + nrDeclaracaoProvincial;
            txtSituacao.Value = "Regularizada";
            txtAno.Value = ano;
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            xrPictureBox50anos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "logo.png");

            txtCprmEndereco.Value = localizaCprm;
            txtDataImpressao.Value = dataValido.ToUpper();
            txtNrDeclaracaoProvincial.Value = nim;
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

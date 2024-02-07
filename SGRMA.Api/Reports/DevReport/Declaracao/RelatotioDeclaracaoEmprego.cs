using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using System;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace SGRMA.Api.Reports.DevReport.Declaracao
{
    public partial class RelatotioDeclaracaoEmprego : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatotioDeclaracaoEmprego()
        {
            InitializeComponent();
        }

        public void ImprimirDeclaracaoEmprego(string nim, string nome, string designacaoEntidade, string ano, string cprm, string numeroDeclaracao, string localizaCprm, string nomeDelegado, string declaracao, string sexo, string nivelAcademico, string destino, bool militar, string patente, string nrDeclaracaoProvincial, string utilizadorCprm, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + utilizadorCprm.ToUpper();
                txtCrm.Value = "Centro de Recrutamento e Mobilização da " + utilizadorCprm;
                dataValido = "Maputo, aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");

            }
            else
            {
                if (utilizadorCprm == "Zambézia")
                {
                    txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                    txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DA " + utilizadorCprm.ToUpper();
                    txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização da " + utilizadorCprm;
                    dataValido = utilizadorCprm.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
                }
                else
                {
                    txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DE " + utilizadorCprm.ToUpper();
                    txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DE " + utilizadorCprm.ToUpper();
                    txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização de " + utilizadorCprm;
                    dataValido = utilizadorCprm.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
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
                txtNivelAcademico.Value = "(" + nivelAcademico + ")";
            }

            //txtDeclaracaoNo.Value = "Declaração nº ".ToUpper()+ numeroDeclaracao;
            txtDeclaracaoNo.Value = "Declaração nº ".ToUpper() + nrDeclaracaoProvincial;
            txtSituacao.Value = "Regularizada";
            txtAno.Value = ano;
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            //if (cprm == "Cidade de Maputo")
            //{
            //    txtCprmEndereco.Value = "Secretaria Geral Rua Samuel Dabula Nkumbula n° 19   Email  crmcm@tdm.co.mz   telefax n° 21418994  2018 Linha Verde 800123456 ";
            //}
            txtCprmEndereco.Value = localizaCprm;
            txtDataImpressao.Value = dataValido.ToUpper();
            //txtNrDeclaracaoProvincial.Value = nrDeclaracaoProvincial;
            txtNrDeclaracaoProvincial.Value = nim;

        }
    }
}

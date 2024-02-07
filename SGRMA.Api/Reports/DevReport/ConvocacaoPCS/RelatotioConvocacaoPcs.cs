using System;
using System.IO;
using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;
using Microsoft.AspNetCore.Hosting;

namespace SGRMA.Api.Reports.DevReport.ConvocacaoPCS
{
    public partial class RelatotioConvocacaoPcs : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatotioConvocacaoPcs()
        {
            InitializeComponent();
        }
        public void ImprimirConvocacaoMancebosPcs(string cprm, string distrito, string postoAdministrativo,string delegadoSexo, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            txtMinisterioDefesaNacional.Value = "Ministério da Defesa Nacional".ToUpper();
            if (cprm == "Cidade de Maputo")
            {
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
            }
            else
            {
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprm.ToUpper();
            }
            txtCprmTitulo.Value = "CPRM:";
            txtCprmParametro.Value = cprm.ToUpper();
            txtDistritoParametro.Value = distrito.ToUpper();
            txtPostoAdministrativoParametro.Value = postoAdministrativo.ToUpper();
            txtDistritoTitulo.Value = "Distrito:";
            txtPostoAdministrativoTitulo.Value = "P. Administrativo:";
            if (delegadoSexo== "Masculino")
            {
                txtChefeCprm.Value = "O Delegado do CPRM";
            }
            else if (delegadoSexo == "Feminino")
            {
                txtChefeCprm.Value = "A Delegada do CPRM";
            }
            
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");

            if (cprm.ToUpper() == "Provincia de Maputo".ToUpper())
            {
                cprm = "Maputo";
            }

            var docServer = new RichEditDocumentServer();
            if (cprm == "Cidade de Maputo")
            {
                if (delegadoSexo == "Masculino")
                {
                    docServer.Text = "O Centro Provincial de Recrutamento e Mobilização da " + cprm.ToUpper() + ", torna público que os cidadãos constantes neste EDITAL, devem comparecer às ________Horas, do dia ___________ no(a) _________________________________________, para serem submetidos às Provas de Classicação e Selecção";
                }
                else if (delegadoSexo == "Feminino")
                {
                    docServer.Text = "O Centro Provincial de Recrutamento e Mobilização da " + cprm.ToUpper() + ", torna público que os cidadãos constantes neste EDITAL, devem comparecer às ________Horas, do dia ___________ no(a) _________________________________________, para serem submetidos às Provas de Classicação e Selecção";
                }
            }
            else
            {
                if (delegadoSexo == "Masculino")
                {
                    docServer.Text = "O Centro Provincial de Recrutamento e Mobilização da " + cprm.ToUpper() + ", torna público que os cidadãos constantes neste EDITAL, devem comparecer às ________Horas, do dia ___________ no(a) _________________________________________, para serem submetidos às Provas de Classicação e Selecção";
                }
                else if (delegadoSexo == "Feminino")
                {
                    docServer.Text = "O Centro Provincial de Recrutamento e Mobilização da " + cprm.ToUpper() + ", torna público que os cidadãos constantes neste EDITAL, devem comparecer às ________Horas, do dia ___________ no(a) _________________________________________, para serem submetidos às Provas de Classicação e Selecção";
                }
            }
            docServer.Document.DefaultParagraphProperties.LineSpacingType = ParagraphLineSpacing.Multiple;
            docServer.Document.DefaultParagraphProperties.LineSpacingMultiplier = (float)1.5;
            xrRichText1.Text = docServer.RtfText;
            xrRichText1.TextAlignment = TextAlignment.MiddleJustify;
            var dataValido = cprm.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressao.Value = dataValido.ToUpper();

        }


    }
}

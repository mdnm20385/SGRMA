using System;
using System.IO;
using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;
using Microsoft.AspNetCore.Hosting;

namespace SGRMA.Api.Reports.DevReport.Incorporacao
{
    public partial class RelatorioIncorporacao : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatorioIncorporacao()
        {
            InitializeComponent();
        }
        public void ImprimirIncorporacao(string cprmIncorp, string distrito, string postoAdministrativo, string turno, string nivel, string delegadoSexo, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            txtMinisterioDefesaNacional.Value = "Ministério da Defesa Nacional".ToUpper();
            if (cprmIncorp == "Cidade de Maputo")
            {
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprmIncorp!.ToUpper();
            }
            else
            {
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprmIncorp!.ToUpper();
            }

            txtCprmTitulo.Value = "CPRM:";
            txtCprmParametro.Value = cprmIncorp.ToUpper();
            txtDistritoParametro.Value = distrito.ToUpper();
            txtPostoAdministrativoParametro.Value = postoAdministrativo!.ToUpper();
            txtDistritoTitulo.Value = "Distrito:";
            txtPostoAdministrativoTitulos.Value = "P. Administrativo:";
            if (delegadoSexo == "Masculino")
            {
                txtChefeCprm.Value = "O Delegado do CPRM";
            }
            else if (delegadoSexo == "Feminino")
            {
                txtChefeCprm.Value = "A Delegada do CPRM";
            }
            //cprmIncorp.Fonte = new Font("Thoma", 18, FontStyle.Bold);
            //cprmIncorp

            txtSeparador.Value = " ==> ";
            txtSeparadorPosto.Value = "Posto Admin: ";
            txtSeparadorLocalidade.Value = ", Localidade: ";
            txtSeparadorQuarteirao.Value = ", Quarteirao: ";
            txtSeparadorNrCasa.Value = ", Numero Casa: ";
            txtTurno.Value = turno + " Turno";
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            //objectDataSource1.DataSource = manceboIncop;
            xrLabel1.Multiline = true;


            if (cprmIncorp == "Provincia de Maputo")
            {
                cprmIncorp = "Maputo";
            }

            var docServer = new RichEditDocumentServer();
            if (cprmIncorp == "Cidade de Maputo")
            {
                if (delegadoSexo == "Masculino")
                {
                    docServer.Text = "O Centro Provincial de Recrutamento e Mobilização da " + cprmIncorp + ", torna público que os cidadãos constantes neste EDITAL, devem comparecer às ________Horas, do dia ___________ no(a) _________________________________________, para efeitos de incorporação.";
                }
                else if (delegadoSexo == "Feminino")
                {
                    docServer.Text = "O Centro Provincial de Recrutamento e Mobilização da " + cprmIncorp + ", torna público que os cidadãos constantes neste EDITAL, devem comparecer às ________Horas, do dia ___________ no(a) _________________________________________, para efeitos de incorporação.";
                }

            }
            else
            {
                if (delegadoSexo == "Masculino")
                {
                    docServer.Text = "O Centro Provincial de Recrutamento e Mobilização de " + cprmIncorp + ", torna público que os cidadãos constantes neste EDITAL, devem comparecer às ________Horas, do dia ___________ no(a) _________________________________________, para efeitos de incorporação.";
                }
                else if (delegadoSexo == "Feminino")
                {
                    docServer.Text = "O Centro Provincial de Recrutamento e Mobilização de " + cprmIncorp + ", torna público que os cidadãos constantes neste EDITAL, devem comparecer às ________Horas, do dia ___________ no(a) _________________________________________, para efeitos de incorporação.";
                }

            }

            txtNivel.Value = nivel;
            docServer.Document.DefaultParagraphProperties.LineSpacingType = ParagraphLineSpacing.Multiple;
            docServer.Document.DefaultParagraphProperties.LineSpacingMultiplier = (float)1.5;
            xrRichText1.Text = docServer.RtfText;
            xrRichText1.TextAlignment = TextAlignment.MiddleJustify;
            var dataValido = cprmIncorp.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressao.Value = dataValido.ToUpper();
        }
    }
}

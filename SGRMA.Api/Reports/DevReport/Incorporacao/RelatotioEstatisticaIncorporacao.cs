using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using DevExpress.XtraRichEdit;
using Microsoft.AspNetCore.Hosting;

namespace SGRMA.Api.Reports.DevReport.Incorporacao
{
   
    public partial class RelatotioEstatisticaIncorporacao : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatotioEstatisticaIncorporacao()
        {
            InitializeComponent();
        }
        public void ImprimirEstatisticaIncorporacao(string cprmIncorp, string delegadoSexo, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprmIncorp == "Cidade de Maputo" || cprmIncorp == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprmIncorp.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprmIncorp.ToUpper();
                txtAoTitulo.Value = "Tribunal Judicial da Província de Maputo";
                txtCrm.Value = "Centro de Recrutamento e Mobilização da " + cprmIncorp;
                dataValido = "Maputo, aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");

            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprmIncorp.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprmIncorp.ToUpper();
                txtAoTitulo.Value = "Tribunal Judicial da Província de " + cprmIncorp;
                txtCrm.Value = "Centro de Recrutamento e Mobilização de " + cprmIncorp;
                dataValido = cprmIncorp.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            }
            if (delegadoSexo == "Masculino")
            {
                txtSexoDelegado.Value = "O Delegado".Trim();
                txtGabineteDelegado.Value = "Gabinete do delegado".ToUpper();
            }
            else if(delegadoSexo == "Feminino")
            {
                txtSexoDelegado.Value = "A Delegada".Trim();
                txtGabineteDelegado.Value = "Gabinete da delegada".ToUpper();
            }
            
            txtRecrutasIncorp.Value = "Incorporação de Recrutas por Especialidade".ToUpper();
            txtSituacao.Value = "não tem Situação Regularizado";

            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            if (cprmIncorp == "Cidade de Maputo")
            {
                txtCprmEndereco.Value = "Secretaria Geral Rua Samuel Dabula Nkumbula n° 19   Email  crmcm@tdm.co.mz   telefax n° 21418994  2018 Linha Verde 800123456 ";
            }
            
            //Label teste = new Label();
            //var font = new Font(teste.Font.FontFamily, teste.Font.Size, FontStyle.Bold);
            //var richTextBox = new RichTextBox();

            //richTextBox.SelectedText = "Welcome, ";
            //richTextBox.SelectionFont = new Font(richTextBox.Font, FontStyle.Bold);
            //string ss = richTextBox.Text;
           
            var docServer1 = new RichEditDocumentServer();
            docServer1.Document.DefaultCharacterProperties.FontSize = 16;
            docServer1.Document.DefaultCharacterProperties.ForeColor = Color.Red;
           
            txtDataImpressao.Value = dataValido.ToUpper();
            //objectDataSource1.DataSource = manceboIncop;


        }
    }
}

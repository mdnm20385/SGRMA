using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using DevExpress.XtraRichEdit;

namespace SGRMA.Api.Reports.DevReport.Estatisticas.MapaEstatisticaSituacao
{
    public partial class MapaEstatisticoEstadoMancebo : DevExpress.XtraReports.UI.XtraReport
    {
        public string Qry;
        public MapaEstatisticoEstadoMancebo()
        {
            InitializeComponent();
        }
        public void ImprimirEstatManceboEstado(string cprm,string tipoMapa,string mapaDescricao, DataTable dtManc, List<Provincias> estatProv)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
                txtTitulo.Value = (tipoMapa+" de Mancebos "+mapaDescricao).ToUpper();
                txtCrm.Value = "Centro de Recrutamento e Mobilização da " + cprm;
                dataValido = "Maputo, aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");

            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprm.ToUpper();
                txtTitulo.Value = (tipoMapa + " de Mancebos " + mapaDescricao).ToUpper();
                txtCrm.Value = "Centro de Recrutamento e Mobilização de " + cprm;
                dataValido = cprm.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            }
            
            //xrPictureBoxSimbolos.ImageUrl = Application.StartupPath + "\\Simbolo\\Simbolo_Republica.jpg";
            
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
            objectDataSource1.DataSource = estatProv;

            
            var dr = dtManc.CreateDataReader();
            if (dr.HasRows.Equals(true))
            {
                while (dr.Read())
                {
                    xrChart.Series["Series 1"].Points.AddPoint(Convert.ToString(dr[0]), Convert.ToInt32(dr[1].ToString()));
                }
            }

            var prov = estatProv;

        }
    }
}

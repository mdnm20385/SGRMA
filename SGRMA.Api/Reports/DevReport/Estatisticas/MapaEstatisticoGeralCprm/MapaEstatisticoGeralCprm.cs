using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using DevExpress.XtraRichEdit;

namespace SGRMA.Api.Reports.DevReport.Estatisticas.MapaEstatisticoGeralCprm
{
    public partial class MapaEstatisticoGeralCprm : DevExpress.XtraReports.UI.XtraReport
    {
       
        public string Qry;
        public MapaEstatisticoGeralCprm()
        {
            InitializeComponent();
        }
        public void ImprimirMapaEstatGeralCprm(string cprm, string tipoMapa, string mapaDescricao, DateTime dtpInicio, DateTime dtpFim, string qry, List<Provincias> esfectivoProv)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
                //txtTitulo.Value = (tipoMapa+" de Mancebos "+mapaDescricao).ToUpper();
                txtTitulo.Value = mapaDescricao.ToUpper();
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
            objectDataSource1.DataSource = esfectivoProv;
            txtDataMapa.Value = "Mapa de: " + dtpInicio.ToString("dd-MM-yyyy") + " à " + dtpFim.ToString("dd-MM-yyyy");
        }
        private void xrTableCellCprmTotal_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var r1 = Convert.ToInt32(xrTableCellTotalCDelgado.Text);
            var r2 = Convert.ToInt32(xrTableCellTotalNiassa.Text);
            var r3 = Convert.ToInt32(xrTableCellTotalNampula.Text);
            var r4 = Convert.ToInt32(xrTableCellTotalZambezia.Text);
            var r5 = Convert.ToInt32(xrTableCellTotalTete.Text);
            var r6 = Convert.ToInt32(xrTableCellTotalManica.Text);
            var r7 = Convert.ToInt32(xrTableCellTotalSofala.Text);
            var r8 = Convert.ToInt32(xrTableCellTotalInhambane.Text);
            var r9 = Convert.ToInt32(xrTableCellTotalGaza.Text);
            var r10 = Convert.ToInt32(xrTableCellTotalProvMaputo.Text);
            var r11 = Convert.ToInt32(xrTableCellTotalCMaputo.Text);
            xrTableCellCprmTotal.Text = (r1 + r2 + r3 + r4 + r5 + r6 + r7 + r8 + r9 + r10 + r11).ToString();
        }

        private void xrTableCellTotalGeral_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var r1 = Convert.ToInt32(xrTableCellCDelgado.Text);
            var r2 = Convert.ToInt32(xrTableCellNiassa.Text);
            var r3 = Convert.ToInt32(xrTableCellNampula.Text);
            var r4 = Convert.ToInt32(xrTableCellZambezia.Text);
            var r5 = Convert.ToInt32(xrTableCellTete.Text);
            var r6 = Convert.ToInt32(xrTableCellManica.Text);
            var r7 = Convert.ToInt32(xrTableCellSofala.Text);
            var r8 = Convert.ToInt32(xrTableCellInhambane.Text);
            var r9 = Convert.ToInt32(xrTableCellGaza.Text);
            var r10 = Convert.ToInt32(xrTableCellProvMaputo.Text);
            var r11 = Convert.ToInt32(xrTableCellCMaputo.Text);
            xrTableCellTotalGeral.Text = (r1 + r2 + r3 + r4 + r5 + r6 + r7 + r8 + r9 + r10 + r11).ToString();
            
            DataTable table=new DataTable();
            table.Columns.Add("nomeProv", typeof(string));
            table.Columns.Add("efectivo", typeof(int));
            table.Rows.Add("Cabo Delgado", r1);
            table.Rows.Add("Niassa", r2);
            table.Rows.Add("Nampula", r3);
            table.Rows.Add("Zambézia", r4);
            table.Rows.Add("Tete", r5);
            table.Rows.Add("Manica", r6);
            table.Rows.Add("Sofala", r7);
            table.Rows.Add("Inhambane", r8);
            table.Rows.Add("Gaza", r9);
            table.Rows.Add("Provícia de Maputo", r10);
            table.Rows.Add("Cidade de Maputo", r11);
            for (int i = 0; i < table.Rows.Count; i++)
            {
                xrChart1.Series["Series 1"].Points.AddPoint(Convert.ToString(table.Rows[i]["nomeProv"]), Convert.ToInt32(table.Rows[i]["efectivo"]));
            }
        }
        
    }
}

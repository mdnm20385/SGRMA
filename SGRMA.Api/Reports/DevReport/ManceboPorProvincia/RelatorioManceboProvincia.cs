using System;
using System.Collections.Generic;
using System.Net.Mime;
using SGRMA.Model;

namespace SGRMA.Api.Reports.DevReport.ManceboPorProvincia
{
    public partial class RelatorioManceboProvincia : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatorioManceboProvincia()
        {
            InitializeComponent();
        }
        public void LoadRelatorio(string provincia, DateTime datInicio, DateTime datFim, string totl, List<Mancebo> mancebos)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();

            if (provincia == "Cidade de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + provincia.ToUpper();
                txtCRM.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + provincia.ToUpper();
                txtTitulo.Value = "LISTA DE MANCEBO DA ".ToUpper() + provincia.ToUpper();
            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + provincia.ToUpper();
                txtCRM.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + provincia.ToUpper();
                txtTitulo.Value = "LISTA DE MANCEBO DE ".ToUpper() + provincia.ToUpper();
            }
         
            
            var dataValido = provincia.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressao.Value = dataValido.ToUpper();
            txtDataInicio_Fim.Value = "Intervalo de: " + datInicio.ToString("dd-MM-yyyy") + " até " + datFim.ToString("dd-MM-yyyy");
            total.Value = totl;
            //xrPictureBoxSimbolos.ImageUrl = MediaTypeNames.Application.StartupPath + "\\Simbolo\\Simbolo_Republica.jpg";
            objectDataSource1.DataSource = mancebos;

        }


    }
}

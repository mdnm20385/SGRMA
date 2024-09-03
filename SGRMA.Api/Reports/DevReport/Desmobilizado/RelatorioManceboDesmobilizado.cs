using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;

namespace SGRMA.Api.Reports.DevReport.Desmobilizado
{
    public partial class RelatorioManceboDesmobilizado : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatorioManceboDesmobilizado()
        {
            InitializeComponent();
        }
        public void ImprimirListaDesmobilizado(string cprm, DateTime dataDesmInicio, DateTime dataDesmFim, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            if (cprm.Contains("Cidade"))
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
                var titulo = "Lista de desmobilizados do CPRM da " + cprm;
                txtTitulo.Value = titulo.ToUpper();
            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprm.ToUpper();
                var titulo = "Lista de desmobilizados do CPRM de " + cprm;
                txtTitulo.Value = titulo.ToUpper();
            }

            txtDataInicio.Value = "Data Demobilização de: " + dataDesmInicio.ToString("dd-MM-yyyy")+" à "+ dataDesmFim.ToString("dd-MM-yyyy");
            var dataValido = cprm.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressa.Value = dataValido.ToUpper();
            xrPictureBoxSimbolo.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
        }

    }
}

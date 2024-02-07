using System;
using System.Collections.Generic;

namespace SGRMA.Api.Reports.DevReport.Desmobilizado
{
    public partial class RelatorioManceboDesmobilizado : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatorioManceboDesmobilizado()
        {
            InitializeComponent();
        }
        public void ImprimirListaDesmobilizado(string nomeDelegado, string sexo, string nivelAcademico, bool militar, string patente, string cprmListar, string orgaoListar, string unidadeListar, DateTime dtpInicio, DateTime dtpFim, string qry, List<ManceboDesmobilizado> listaMancebo)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            var titulo = "Lista de desmobilizados do CPRM de " + cprmListar;
            if (cprmListar == "Cidade de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprmListar.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprmListar.ToUpper();
                txtTitulo.Value = titulo.ToUpper();
            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprmListar.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprmListar.ToUpper();
                txtTitulo.Value = titulo.ToUpper();
            }

            txtDataInicio.Value = "Data Demobilização de: " + dtpInicio.ToString("dd-MM-yyyy")+" à "+ dtpFim.ToString("dd-MM-yyyy");
            var dataValido = cprmListar.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressa.Value = dataValido.ToUpper();
            //xrPictureBoxSimbolo.ImageUrl = Application.StartupPath + "\\Simbolo\\Simbolo_Republica.jpg";
            objectDataSource1.DataSource = listaMancebo;
        }

    }
}

using System;
using System.Collections.Generic;
using DevExpress.XtraPrinting;

namespace SGRMA.Api.Reports.DevReport.ControlRegistoUtilizador
{
    public partial class ReportControlRegistoUtilizador : DevExpress.XtraReports.UI.XtraReport
    {
        public ReportControlRegistoUtilizador()
        {
            InitializeComponent();
        }
        public void ImprimirRegistoUtilizadorses(string cprm, string nomeAdministrador, List<ControlRegistoUtilizador> utilizadors)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();

            if (cprm == "Cidade de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprm.ToUpper();
                txtCRM.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprm.ToUpper();
                txtCRM.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprm.ToUpper();
            }
            
            txtTitulo.Value = "Lista dos utilizadores do sistema".ToUpper();
            txtTitulos.TextAlignment = TextAlignment.MiddleCenter;
            txtAdministradorQueRegistou.Value = "Administrador(a): " + nomeAdministrador.ToUpper();
            var dataValido = cprm.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressao.Value = dataValido.ToUpper();
            //xrPictureBoxSimbolos.ImageUrl = Application.StartupPath + "\\Simbolo\\Simbolo_Republica.jpg";
            objectDataSource1.DataSource = utilizadors;
        }


    }
}

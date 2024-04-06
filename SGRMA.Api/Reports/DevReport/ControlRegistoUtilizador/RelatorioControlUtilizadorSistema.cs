using System;
using System.IO;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Microsoft.AspNetCore.Hosting;

namespace SGRMA.Api.Reports.DevReport.ControlRegistoUtilizador
{
    public partial class RelatorioControlUtilizadorSistema : XtraReport
    {
        public RelatorioControlUtilizadorSistema()
        {
            InitializeComponent();
        }

        public void ImprimirControlUtilizadorSistema(string cprm, string nomeUtilizador, DateTime dataInicio, DateTime dataFim, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();

            if (cprm == "Cidade de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprm.ToUpper();
            }

            txtTitulo.Value = "Nº de FIRM Inseridas".ToUpper();
            xrLabelTitulo.TextAlignment = TextAlignment.MiddleCenter;
            txtDataInicio_Fim.Value = "Intervalo de: " + dataInicio.ToString("dd-MM-yyyy") + " à " + dataFim.ToString("dd-MM-yyyy");
            txtNomeUtilizador.Value ="Operador(a) "+ nomeUtilizador;
            var dataValido = cprm.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressao.Value = dataValido.ToUpper();
            xrPictureBoxSimbolo.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            
        }


    }

}

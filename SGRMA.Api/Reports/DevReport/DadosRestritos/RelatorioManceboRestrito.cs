using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;

namespace SGRMA.Api.Reports.DevReport.DadosRestritos
{
    public partial class RelatorioManceboRestrito : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatorioManceboRestrito()
        {
            InitializeComponent();
        }
        public void ImprimirControloDadosManceboRegistado(DateTime dataRegisto, string nomeUtilizador, string cprm, string descricaoEvento, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            var titulo = string.Empty;
            if (descricaoEvento.Equals("Inserir FIRM".Trim()))
            {
                titulo = "Controlo de Inserção de FIRM no SGRM".ToUpper();
            }
            
            if (cprm == "Cidade de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
                txtTitulo.Value = titulo.ToUpper();
            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprm.ToUpper();
                txtTitulo.Value = titulo.ToUpper();
            }


            txtDataRegisto.Value = "Data de Registo: " + dataRegisto.ToString("dd-MM-yyyy");
            txtNomeUtilizador.Value = "Operador(a): "+nomeUtilizador.ToUpper();
            txtDescricaoEvento.Value = descricaoEvento;
            var dataValido = cprm.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressa.Value = dataValido.ToUpper();
            xrPictureBoxSimbolo.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            //xrPictureBoxSimbolo.ImageUrl = Application.StartupPath + "\\Simbolo\\Simbolo_Republica.jpg";
            //objectDataSource1.DataSource = manceboRestritos;
        }

    }
}

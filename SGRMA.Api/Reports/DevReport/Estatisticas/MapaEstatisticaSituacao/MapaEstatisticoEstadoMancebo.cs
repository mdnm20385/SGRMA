using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using DevExpress.CodeParser;
using DevExpress.XtraRichEdit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.Api.Reports.DevReport.Estatisticas.MapaEstatisticaSituacao
{
    public partial class MapaEstatisticoEstadoMancebo : DevExpress.XtraReports.UI.XtraReport
    {
        public string Qry;
        public MapaEstatisticoEstadoMancebo()
        {
            InitializeComponent();
        }
        public void ImprimirEstatManceboEstado(string cprm, string situacao, string tipoMapa, DateTime dataInicio, DateTime dataFim,string lista, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
                txtTitulo.Value = (tipoMapa + " de Mancebos " + situacao).ToUpper();
                txtCrm.Value = "Centro de Recrutamento e Mobilização da " + cprm;
                dataValido = "Maputo, aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");

            }
            else
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprm.ToUpper();
                txtTitulo.Value = (tipoMapa + " de Mancebos " + situacao).ToUpper();
                txtCrm.Value = "Centro de Recrutamento e Mobilização de " + cprm;
                dataValido = cprm.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            }
            
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            
            var docServer1 = new RichEditDocumentServer();
            docServer1.Document.DefaultCharacterProperties.FontSize = 16;
            docServer1.Document.DefaultCharacterProperties.ForeColor = Color.Red;
            txtDataMapa.Value = "Mapa de: " + dataInicio.ToString("dd-MM-yyyy") + " à " + dataFim.ToString("dd-MM-yyyy");


            txtDataImpressao.Value = dataValido.ToUpper();

            var dtManc = new DataTable();
            dtManc.Clear();
            dtManc.Columns.Add("cprm", typeof(string));
            dtManc.Columns.Add("contador", typeof(int));

            var listaProv = lista.Trim();
            var listProv = JsonConvert.DeserializeObject<List<ProvinciaDto>>(listaProv);

            foreach (var item in listProv.AsEnumerable())
            {

                var type = item.GetType();
                PropertyInfo[] properties = type.GetProperties();

                foreach (PropertyInfo property in properties)
                {
                    string propertyName = property.Name;
                    object propertyValue = property.GetValue(item);

                    if (propertyName == "CaboDelgado")
                    {
                        propertyName = "Cabo Delgado";
                    }
                    if (propertyName == "ProvinciaMaputo")
                    {
                        propertyName = "Provincia de Maputo";
                    }
                    if (propertyName == "CidadeMaputo")
                    {
                        propertyName = "Cidade de Maputo";
                    }
                    if (propertyName == "Zambezia")
                    {
                        propertyName = "Zambézia";
                    }

                    if (propertyValue!=null && propertyValue!="")
                    {
                        dtManc.Rows.Add(propertyName, Convert.ToInt32(propertyValue));
                    }
                }

            }


            var dr = dtManc.CreateDataReader();
            if (dr.HasRows.Equals(true))
            {
                while (dr.Read())
                {
                    xrChart.Series["Series 1"].Points.AddPoint(Convert.ToString(dr[0]), Convert.ToInt32(dr[1].ToString()));
                }
            }


        }
    }
}

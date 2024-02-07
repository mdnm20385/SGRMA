using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;

namespace SGRMA.Api.Reports.DevReport.Declaracao
{
    public partial class RelatotioDeclaracaoRefratario : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatotioDeclaracaoRefratario()
        {
            InitializeComponent();
        }

        public void ImprimirDeclaracaoRefratario(string nim, string nome,string designacaoEntidade, string ano,string cprm,string destino, string numeroDeclaracao, string localizaCprm, string nomeDelegado, string declaracao, string sexo, string nivelAcademico,bool militar,string patente,string utilizadorCprm, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + utilizadorCprm.ToUpper();
                
                txtAoTitulo.Value = destino;
                txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização da " + utilizadorCprm;
                dataValido = "Maputo, aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");

            }
            else
            {
                if (utilizadorCprm == "Zambézia")
                {
                    txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                    txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DA " + utilizadorCprm.ToUpper();
                    
                    txtAoTitulo.Value = destino;
                    txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização da " + utilizadorCprm;
                    dataValido = utilizadorCprm.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
                }
                else
                {
                    txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DE " + utilizadorCprm.ToUpper();
                    txtCprm.Value = "CENTRO PROVINCIAL DE RECRUTAMENTO E MOBILIZAÇÃO DE " + utilizadorCprm.ToUpper();
                    
                    txtAoTitulo.Value = destino;
                    txtCrm.Value = "Centro Provincial de Recrutamento e Mobilização de " + utilizadorCprm;
                    dataValido = utilizadorCprm.ToUpper() + ", aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
                }
                    
            }
            if (sexo == "Masculino")
            {
                txtSexoDelegado.Value = "O Delegado".Trim();
                txtGabineteDelegado.Value = "Gabinete do delegado".ToUpper();
            }
            else if(sexo== "Feminino")
            {
                txtSexoDelegado.Value = "A Delegada".Trim();
                txtGabineteDelegado.Value = "Gabinete da delegada".ToUpper();
            }
            txtNomeDelegado.Value = nomeDelegado;
            if (militar)
            {
                txtNivelAcademico.Value = "(" + patente + ")";
            }
            else
            {
                txtNivelAcademico.Value = "(" + nivelAcademico + ")";
            }
            
            
            txtDeclaracaoNo.Value = "Declaração nº ".ToUpper()+ numeroDeclaracao;
            txtSituacao.Value = "não tem a Situação Militar Regularizada,";
            txtOriginal.Value = "90";
            txtAno.Value=ano;
            txtAoA.Value = designacaoEntidade;
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");

            txtNome.Value = nome;
            txtCprmEndereco.Value = localizaCprm;
            txtDataImpressao.Value = dataValido.ToUpper();


        }
    }
}

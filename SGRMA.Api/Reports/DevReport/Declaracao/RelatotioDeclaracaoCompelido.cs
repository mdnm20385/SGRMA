using System;
using System.Drawing;
using System.IO;
using DevExpress.XtraRichEdit;
using Microsoft.AspNetCore.Hosting;

namespace SGRMA.Api.Reports.DevReport.Declaracao
{
    public partial class RelatotioDeclaracaoCompelido : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatotioDeclaracaoCompelido()
        {
            InitializeComponent();
        }

        public void ImprimirDeclaracaoCompelido(string nim, string nome, string designacaoEntidade, string ano,string cprm,string destino, string nrDeclaracao, string localizacao, string nomeDelegado, string declaracao, string sexo, string nivelAcademico,bool militar,string patente,string utilizadorCprm, IWebHostEnvironment hostingEnvironment)
        {
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            string dataValido;
            if (cprm == "Cidade de Maputo" || cprm == "Provincia de Maputo")
            {
                txtGovernoCidadeDe.Value = "CONSELHO DOS SERVIÇOS PROVINCIAIS DE REPRESENTAÇÃO DO ESTADO DA " + utilizadorCprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + utilizadorCprm.ToUpper();
                
                txtAoTitulo.Value = destino;
                txtCrm.Value = "Centro de Recrutamento e Mobilização da " + cprm;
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
            
           
            txtDeclaracaoNo.Value = "Declaração nº ".ToUpper()+ nrDeclaracao;
            txtSituacao.Value = "não tem a Situação Militar Regularizada,";
            txtOriginal.Value = "90";
            txtAoA.Value = designacaoEntidade;
            txtAno.Value=ano;
            xrPictureBoxSimbolos.ImageUrl = Path.Combine(hostingEnvironment.WebRootPath, "Simbolo", "Simbolo_Republica.jpg");
            if (cprm == "Cidade de Maputo")
            {
                txtCprmEndereco.Value = "Secretaria Geral Rua Samuel Dabula Nkumbula n° 19   Email  crmcm@tdm.co.mz   telefax n° 21418994  2018 Linha Verde 800123456 ";
            }
            
            //Label teste = new Label();
            //var font = new Font(teste.Font.FontFamily, teste.Font.Size, FontStyle.Bold);
            //teste.Text = nome;


            //var richTextBox = new RichTextBox();

            //richTextBox.SelectedText = "Welcome, ";
            //richTextBox.SelectionFont = new Font(richTextBox.Font, FontStyle.Bold);
            //string ss = richTextBox.Text;
            var docServer1 = new RichEditDocumentServer();
            docServer1.Text = nome;
            docServer1.Document.DefaultCharacterProperties.FontSize = 16;
            docServer1.Document.DefaultCharacterProperties.ForeColor = Color.Red;
            Font fnt = new Font("Verdana", 8F, FontStyle.Italic, GraphicsUnit.Point);

            string mystring = @"my first string";


            var conteudo = "Para os devidos efeitos, o Centro de Recrutamento e Mobilização da " + cprm +
                ", declara que a (o) Cidadão " + nome + ", " + txtSituacao.Value + " por não ter se apresentado às Provas" +
                           " de Classificação e Selecção (PCS's), a que foi convocado em " + ano + ", nos termos" +
                           " do Artigo nº 17 da Lei 32/2009, de 25 de Novembro, " + declaracao;

            var nota = "NB: Compelido é o cidadão que tendo feito o Recenseamento Militar, foi convocado para as PCS's e não se apresentou";
            txtNome.Value = nome;
            txtCprmEndereco.Value = localizacao;

            txtDataImpressao.Value = dataValido.ToUpper();


        }
    }
}

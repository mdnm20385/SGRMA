using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using DevExpress.XtraReports.UI;

namespace SGRMA.Api.Reports.DevReport.ControloUserFormulario
{
    public partial class RelatorioControloUserFormulario : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatorioControloUserFormulario()
        {
            InitializeComponent();

        }
        public void ImprimirControloUserForm(string cprm, string nome, DateTime dtpInicio, DateTime dtpFim,bool dnhr, List<ControloUserForm> controloUserForm)
        {
            
            txtRepublicaMocambique.Value = "REPÚBLICA DE MOÇAMBIQUE".ToUpper();
            var titulo = @"Controlo de Acesso ao Formulário de Utilizador: " + nome;
            if (cprm == "Cidade de Maputo" && !dnhr)
            {
                txtGovernoCidadeDe.Value = "GOVERNO DA " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DA ".ToUpper() + cprm.ToUpper();
                txtTitulo.Value = titulo.ToUpper();
            }
            else if (!dnhr)
            {
                txtGovernoCidadeDe.Value = "GOVERNO DE " + cprm.ToUpper();
                txtCprm.Value = "CENTRO DE RECRUTAMENTO E MOBILIZAÇÃO DE " + cprm.ToUpper();
                txtTitulo.Value = titulo.ToUpper();
            }
            else if (dnhr)
            {
                txtGovernoCidadeDe.Value = @"MINISTÉRIO DA DEFESA NACIONAL";
                txtCprm.Value = @"DIRECÇÃO NACIONAL DE RECURSOS HUMANOS";
                txtTitulo.Value = titulo.ToUpper();
            }
            txtDataInicio.Value = "Controlo de entrada de: " + dtpInicio.ToString("dd-MM-yyyy") + " à " + dtpFim.ToString("dd-MM-yyyy");
            var dataValido = cprm.ToUpper() + " , aos " + DateTime.Now.ToString("dd' de 'MMMM' de 'yyyy");
            txtDataImpressa.Value = dataValido.ToUpper();
            //xrPictureBoxSimbolo.ImageUrl = MediaTypeNames.Application.StartupPath + "\\Simbolo\\Simbolo_Republica.jpg";

            int entradas = 0;
            int saidas = 0;
            int eventos = controloUserForm.Count;
            foreach (var item in controloUserForm)
            {
                if (item.DescricaoFormulario == @"Início da Sessão".Trim())
                {
                    entradas = entradas + 1;
                }
                if (item.DescricaoFormulario == @"Fim da Sessão".Trim())
                {
                    saidas = saidas + 1;
                }
            }
            
            txtEventos.Value = eventos == 1 ? @" "+eventos + @" Evento" : @" " + eventos + @" Eventos";
            txtEntradas.Value = entradas == 1 ? @"           " + entradas + @" Entrada" : @" " + entradas + @" Entradas";
            txtSaidas.Value = saidas == 1 ? @" " + saidas + @" Saida" : @" " + saidas + @" Saidas";
            ods.DataSource = controloUserForm;
        }

        private void xrTableControloAccesso_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //int current = xrTableControloAccesso
            //XRTable table = xrTableControloAccesso as XRTable;
            //XRTableRow row = sender as XRTableRow;
            //foreach (XRTableRow row in xrTableControloAccesso.Rows)
            //{
            //    //var value = row[""][0].Text;
            //    //xrTableControloAccesso.Rows[0].Cells[]
            //    //foreach (var cell in row.Cells)
            //    //{
            //    //    var value = row.Cells[""].Text;
            //    //}
            //}
            //for (int i = 0; i < xrTableControloAccesso.Rows.Count; i++)
            //{
            //    var test = i;
            //    //var value = xrTableControloAccesso.Rows[i].Cells["DescricaoFormulario"].Text;
            //    //var value = xrTableControloAccesso.Rows[i].Cells["xrTDescricao"].Text;
            //    var value = xrTableControloAccesso.Rows[i].Cells[1].Value;

            //    //if (value.Trim()== @"Início da Sessão".Trim())
            //    //{
            //    //    xrTableControloAccesso.Rows[i].BackColor=Color.Red;
            //    //}
            //}

            //if ((MainDataDetailReport.))
            //{
                
            //}
        }

        private void xrTableControloAccesso_AfterPrint(object sender, EventArgs e)
        {
            //var teste=xrTableControloAccesso.Rows.Count;
            var teste=this.RowCount;
            //for (int i = 0; i < xrTableControloAccesso.Rows.Count; i++)
            //{
            //    //var value = xrTableControloAccesso.Rows[i].Cells["DescricaoFormulario"].Text;
            //    //var value = xrTableControloAccesso.Rows[i].Cells["xrTDescricao"].Text;
            //    var value = xrTableControloAccesso.Rows[i].Cells[1].Value.ToString();
            //    if (value == @"Início da Sessão".Trim())
            //    {
            //        var test = i;
            //        xrTableControloAccesso.Rows[i].BackColor = Color.Red;
            //    }
            //    else if (value != @"Início da Sessão".Trim())
            //    {
            //        xrTableControloAccesso.Rows[i].BackColor = Color.Transparent;
            //    }


            //    //for (int j = 0; j < xrTableControloAccesso.Rows[i].Cells.Count; j++)
            //    //{
            //    //    var value = xrTableControloAccesso.Rows[i].Cells[j].Value;
            //    //    if (value == null) continue;
            //    //    if (value.ToString() == @"Início da Sessão".Trim())
            //    //    {
            //    //        var test = i;
            //    //        xrTableControloAccesso.Rows[i].BackColor = Color.Red;
            //    //    }
            //    //    else if (value.ToString() != @"Início da Sessão".Trim())
            //    //    {
            //    //        xrTableControloAccesso.Rows[i].BackColor = Color.Transparent;
            //    //    }

            //    //}
            //}

            //for (var i = 0; i < xrTableControloAccesso.Rows.Count; i++)
            //{
            //    var value = xrTableControloAccesso.Rows[i].Cells[1].Value;
            //    if (value == null) continue;
            //    if (value.ToString() == @"Início da Sessão".Trim())
            //    {
            //        var test = i;
            //        xrTableControloAccesso.Rows[i].BackColor = Color.Red;
            //    }
            //    else if (value.ToString() != @"Início da Sessão".Trim())
            //    {
            //        xrTableControloAccesso.Rows[i].BackColor = Color.Transparent;
            //    }
            //}

            //foreach (XRTableRow row in xrTableControloAccesso.Rows)
            //{
            //    foreach (XRTableCell cell in row.Cells)
            //    {
                    
            //        if (cell.Text== @"Início da Sessão".Trim())
            //        {
            //            row.BackColor = Color.Red;
            //        }
            //        else if (cell.Text != @"Início da Sessão".Trim())
            //        {
            //            row.BackColor = Color.Transparent;
            //        }
            //    }
            //}

            //XRTableRow tr = new XRTableRow();
            //tr = (XRTableRow)sender;
            //if (tr.Cells[].Text="")
            //{

            //}

            //XRTable table = Report.FindControl("xrTableControloAccesso", true) as XRTable;
            //var linhas = table.Rows.Count;
            //foreach (XRTableRow row in table.Rows)
            //{
            //    foreach (XRTableCell cell in row.Cells)
            //    {
            //        if (cell.Text == @"Início da Sessão".Trim())
            //        {

            //        }
            //    }
            //}

            XRTableCell tableCell = sender as XRTableCell;

            var row = xrTableControloAccesso.AllControls<XRTableRow>();
            var count=row.Count();

            //tableCell.Report.GetCurrentRow();
            //var celula = tableCell.Report.GetCurrentColumnValue("1");
            //var celula = tableCell.Report.GetCurrentColumnValue("DescricaoFormulario");
            //double bancoActivo=Convert.ToDouble(tableCell.Report.GetCurrentColumnValue("xrTDescricao"));
            //if (bancoActivo==0)
            //{
            //    tableCell.BackColor = Color.Gray;
            //}
            //else
            //{
            //    tableCell.BackColor = Color.Transparent;
            //}

            //XRTableRow tr = new XRTableRow();
            //tr = (XRTableRow)sender;
            //tr.Cells[1].Text = @"Início da Sessão".Trim();
            //var linha = tr.Cells[1].Text;

            //int current =DetailReport
            //XRTableRow rowss = sender as XRTableRow;
            //XRTableRow rowss = xrTableControloAccesso.Rows.LastRow;
            //if (rowss.Cells[1].Text== @"Início da Sessão".Trim())
            //{
            //    rowss.BackColor = Color.Red;
            //}
            //else if (rowss.Cells[1].Text == @"Fim da Sessão".Trim())
            //{
            //    rowss.BackColor = Color.Yellow;
            //}
            //else
            //{
            //    rowss.BackColor = Color.Transparent;
            //}

            //xrControlStyleInicioSessao
        }
    }
}

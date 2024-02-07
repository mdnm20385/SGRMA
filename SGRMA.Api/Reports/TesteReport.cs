using DevExpress.XtraReports.UI;

namespace SGRMA.Api.Reports
{
    public partial class TesteReport : XtraReport
    {
        public TesteReport()
        {
            InitializeComponent();
        }
        public void ImprimirRegistoUtilizadorses(string t1)
        {
            txtRepublicaMocambique.Value = t1;
        }
    }
}

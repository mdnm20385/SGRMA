using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SGRMA.Api.Reports;
using SGRMA.BLL.Servico.Interface;
using SGRMA.Model;
using DevExpress.AspNetCore.Reporting.QueryBuilder.Native.Services;
using DevExpress.AspNetCore.Reporting.QueryBuilder;
using DevExpress.AspNetCore.Reporting.ReportDesigner.Native.Services;
using DevExpress.AspNetCore.Reporting.ReportDesigner;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer;

namespace SGRMA.Api.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    //public class ReportController : ControllerBase
    //{
    //    private readonly IReportService _reportService;
    //    //private readonly DocumentViewer documentViewer1;

    //    public ReportController(IReportService reportService)
    //    {
    //        _reportService = reportService;
    //    }

    //    [HttpGet]
    //    [Route("Lista")]
    //    public async Task<IActionResult> Lista()
    //    {
    //        var test = new TesteReport();
    //        DevExpress.DataAccess.ObjectBinding.ObjectDataSource objds = new DevExpress.DataAccess.ObjectBinding.ObjectDataSource();

    //        //foreach (DevExpress.XtraReports.Parameters.Parameter parameter in test.Parameters)
    //        //{
    //        //    parameter.Visible = false;
    //        //    test.ImprimirRegistoUtilizadorses("", "", "");
    //        //    test.CreateDocument();
    //        //}
    //        return Ok();
    //    }

    //}
    //[Route("DXXRDV")]



    [ApiExplorerSettings(IgnoreApi = true)]
    public class CustomWebDocumentViewerController : WebDocumentViewerController
    {
        public CustomWebDocumentViewerController(IWebDocumentViewerMvcControllerService controllerService) : base(controllerService)
        {
        }
    }
    /*
    public class CustomReportDesignerController : ReportDesignerController
    {
        public CustomReportDesignerController(IReportDesignerMvcControllerService controllerService) : base(controllerService)
        {
        }
    }

    public class CustomQueryBuilderController : QueryBuilderController
    {
        public CustomQueryBuilderController(IQueryBuilderMvcControllerService controllerService) : base(controllerService)
        {
        }
    }*/
}

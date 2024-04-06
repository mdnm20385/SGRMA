using System;
using System.Collections.Generic;
using DevExpress.XtraReports.UI;
using SGRMA.Api.Reports.DevReport.ControloUserFormulario;
using SGRMA.Api.Reports.DevReport.ControlRegistoUtilizador;
using SGRMA.Api.Reports.DevReport.ConvocacaoPCS;
using SGRMA.Api.Reports.DevReport.DadosRestritos;
using SGRMA.Api.Reports.DevReport.Declaracao;
using SGRMA.Api.Reports.DevReport.Desmobilizado;
using SGRMA.Api.Reports.DevReport.Estatisticas;
using SGRMA.Api.Reports.DevReport.Estatisticas.MapaEstatisticaSituacao;
using SGRMA.Api.Reports.DevReport.Estatisticas.MapaEstatisticoGeralCprm;
using SGRMA.Api.Reports.DevReport.Incorporacao;
using SGRMA.Api.Reports.DevReport.ManceboPorProvincia;
using SGRMA.Api.Reports.DevReport.Reservista;
using SGRMA.Model;

namespace SGRMA.Api.Reports
{
    public class ReportsFactory
    {
        public static Dictionary<string, Func<XtraReport>> Reports = new Dictionary<string, Func<XtraReport>>()
        {
            ["TesteReport"] = () => new TesteReport(),
            ["RelatorioControloUserFormulario"] = () => new RelatorioControloUserFormulario(),
            ["RelatorioControlUtilizadorSistema"] = () => new RelatorioControlUtilizadorSistema(),
            ["ReportControlRegistoUtilizador"] = () => new ReportControlRegistoUtilizador(),
            ["EditalPCSPorDistrito"] = () => new RelatotioConvocacaoPcs(),
            ["RelatotioListaMancebosInaptos"] = () => new RelatotioListaMancebosInaptos(),
            ["ListaMancebosProntoClassificar"] = () => new RelatotioListaMancebosProntoClassificar(),
            //["ListaMancebosProntoClassificar"] = () => new RelatotioListaMancebosProntoClassif(),
            ["RelatotioListaMancebosProntoIncorporar"] = () => new RelatotioListaMancebosProntoIncorporar(),
            ["RelatorioManceboRestrito"] = () => new RelatorioManceboRestrito(),
            ["RelatotioDeclaracaoCompelido"] = () => new RelatotioDeclaracaoCompelido(),
            ["RelatotioDeclaracaoEmprego"] = () => new RelatotioDeclaracaoEmprego(),
            ["RelatotioDeclaracaoEstrangeiro"] = () => new RelatotioDeclaracaoEstrangeiro(),
            ["RelatotioDeclaracaoMaiorIdades"] = () => new RelatotioDeclaracaoMaiorIdades(),
            ["RelatotioDeclaracaoMenorIdades"] = () => new RelatotioDeclaracaoMenorIdades(),
            ["RelatotioDeclaracaoRefratario"] = () => new RelatotioDeclaracaoRefratario(),
            ["RelatorioManceboDesmobilizado"] = () => new RelatorioManceboDesmobilizado(),
            ["MapaEstatisticoEstadoMancebo"] = () => new MapaEstatisticoEstadoMancebo(),
            ["MapaEstatisticoGeralCprm"] = () => new MapaEstatisticoGeralCprm(),
            ["RelatorioTestSpreadsheet"] = () => new RelatorioTestSpreadsheet(),
            ["RelatorioIncorporacao"] = () => new RelatorioIncorporacao(),
            ["RelatotioEstatisticaIncorporacao"] = () => new RelatotioEstatisticaIncorporacao(),
            ["RelatorioManceboProvincia"] = () => new RelatorioManceboProvincia(),
            ["RelatorioManceboReservista"] = () => new RelatorioManceboReservista(),
            ["ControlarUtilizadorLista"] = () => new RelatorioManceboReservista(),
            ["ControlarUtilizador"] = () => new RelatorioManceboReservista()
        };
    }
}
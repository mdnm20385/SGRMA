using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using DevExpress.DataAccess.ObjectBinding;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.Extensions;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using SGRMA.Api.Reports.DevReport.ControlRegistoUtilizador;
using SGRMA.Api.Reports.DevReport.ConvocacaoPCS;
using SGRMA.Api.Reports.DevReport.DadosRestritos;
using SGRMA.Api.Reports.DevReport.Declaracao;
using SGRMA.Api.Reports.DevReport.Desmobilizado;
using SGRMA.Api.Reports.DevReport.Estatisticas.MapaEstatisticaSituacao;
using SGRMA.Api.Reports.DevReport.Estatisticas.MapaEstatisticoGeralCprm;
using SGRMA.Api.Reports.DevReport.Incorporacao;
using SGRMA.BLL.GetObject;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model;

namespace SGRMA.Api.Reports.Service
{
    public class CustomReportStorageWebExtension : ReportStorageWebExtension
    {
        readonly string _reportDirectory;
        const string FileExtension = ".repx";
        private readonly IGenericRepository<Mancebo> _manceboRepository;
        private readonly IGenericRepository<Usuar> _usuarRepository;
        private readonly IGenericRepository<Prov> _provRepository;
        private readonly IGenericRepository<Dist> _distRepository;
        private readonly IGenericRepository<Pad> _padRepository;
        private IWebHostEnvironment _hostingEnvironment;
        public CustomReportStorageWebExtension(IWebHostEnvironment env, IGenericRepository<Mancebo> manceboRepository, IWebHostEnvironment hostingEnvironment, IGenericRepository<Prov> provRepository, IGenericRepository<Dist> distRepository, IGenericRepository<Pad> padRepository, IGenericRepository<Usuar> usuarRepository)
        {
            _manceboRepository = manceboRepository;
            _hostingEnvironment = hostingEnvironment;
            _provRepository = provRepository;
            _distRepository = distRepository;
            _padRepository = padRepository;
            _usuarRepository = usuarRepository;
            _reportDirectory = Path.Combine(env.ContentRootPath, "Relatorios");
            if (!Directory.Exists(_reportDirectory))
            {
                Directory.CreateDirectory(_reportDirectory);
            }
        }
        private bool IsWithinReportsFolder(string url, string folder)
        {
            var rootDirectory = new DirectoryInfo(folder);
            var fileInfo = new FileInfo(Path.Combine(folder, url));
            return fileInfo.Directory.FullName.ToLower().StartsWith(rootDirectory.FullName.ToLower());
        }
        public override bool CanSetData(string url) { return true; }
        public override bool IsValidUrl(string url) { return Path.GetFileName(url) == url; }

        byte[] Relatorio { get; set; }
        private int Fonte { get; set; } = 0;
        public string Declaracao { get; set; }
        public override byte[] GetData(string url)
        {
            try
            {
                string[] parts = url.Split("?");
                string reportName = parts[0];
                string parametersString = parts.Length > 1 ? parts[1] : string.Empty;
                XtraReport report = new XtraReport();
                



                if (Directory.EnumerateFiles(_reportDirectory).
                    Select(Path.GetFileNameWithoutExtension).Contains(reportName))
                {
                    byte[] reportBytes = File.ReadAllBytes(
                        Path.Combine(_reportDirectory, reportName + FileExtension));
                    using (MemoryStream ms = new MemoryStream(reportBytes))
                        report = XtraReport.FromStream(ms);
                }
                if (ReportsFactory.Reports.ContainsKey(reportName))
                {
                    report = ReportsFactory.Reports[reportName]();
                }
                if (report != null)
                {
                    // Assign parameters here
                    var parameters = HttpUtility.ParseQueryString(parametersString);
                    var qry = string.Empty;


                    Dictionary<string, string> dictionary = new Dictionary<string, string>();
                    var cond = string.Empty;

                    if (reportName.Trim() == "ListaMancebosProntoClassificar".Trim())
                    {
                        #region Lista Mancebos Pronto Classificar

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        

                        var dataManc = dictionary["dataManc"];
                        var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);

                        var manceboUnico = mancList[0];

                        var sexo = GetSexo(dictionary["delegado"].Trim()).Result;
                        report = CreateReport(manceboUnico.Cprm, sexo.Sexo, "ListaMancebosProntoClassificar");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), dataManc);

                        #endregion

                    }
                    else if (reportName.Trim() == "EditalPCSPorDistrito".Trim())
                    {
                        #region Edital PCS Por Distrito

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        

                        var dataManc = dictionary["dataManc"];
                        var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);

                        var manceboUnico = mancList[0];

                        var sexo = GetSexo(dictionary["delegado"].Trim()).Result;
                        report = CreateReportPcsDist(manceboUnico.Cprm, manceboUnico.Prdist, manceboUnico.Prpadm, sexo.Sexo, "", "", "EditalPCSPorProvincia");
                        report.DataSource = CreateObjectDataSourcePcsDist(reportName, dataManc);

                        #endregion

                    }
                    else if (reportName.Trim() == "EditalPCSPorProvincia".Trim())
                    {

                        #region Edital PCS Por Provincia

                        foreach (var parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var dataManc = dictionary["dataManc"];
                        var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);

                        var manceboUnico = mancList[0];
                        var contador = dictionary["contador"];
                        var delegado = dictionary["delegado"].Trim();

                        var sexo = GetSexo(delegado).Result;
                        report = CreateReportPcsDist(manceboUnico.Cprm, manceboUnico.Prdist, manceboUnico.Prpadm, sexo.Sexo, "", "", "EditalPCSPorProvincia");
                        report.DataSource = CreateObjectDataSourcePcsDist(reportName, dataManc);


                        #endregion
                    }
                    else if (reportName.Trim() == "ListaMancebosProntoIncorporar".Trim())
                    {
                        #region Lista Mancebos Pronto Incorporar 

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        

                        var dataManc = dictionary["dataManc"];
                        var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);

                        var manceboUnico = mancList[0];

                        var sexo = GetSexo(dictionary["delegado"].Trim()).Result;
                        report = CreateReport(manceboUnico.Cprm, sexo.Sexo, "ListaMancebosProntoIncorporar");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), dataManc);
                        #endregion
                    }
                    else if (reportName.Trim() == "EditalIncorporacaoPorDistrito".Trim())
                    {
                        #region Edital Incorporacao Por Distrito

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        
                        var dataManc = dictionary["dataManc"];
                        var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);

                        var manceboUnico = mancList[0];

                        var sexo = GetSexo(dictionary["delegado"].Trim()).Result;
                        report = CreateReportPcsDist(manceboUnico.Cprm, manceboUnico.Prdist,manceboUnico.Prpadm, sexo.Sexo,manceboUnico.Turno,"", "EditalIncorporacaoPorDistrito");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), dataManc);
                        #endregion
                    }
                    else if (reportName.Trim() == "EditalIncorporacaoPorProvincia".Trim())
                    {
                        #region Edital Incorporacao Por Provincia

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        

                        var dataManc = dictionary["dataManc"];
                        var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);

                        var manceboUnico = mancList[0];

                        var sexo = GetSexo(dictionary["delegado"].Trim()).Result;
                        report = CreateReportPcsDist(manceboUnico.Cprm, manceboUnico.Prdist, manceboUnico.Prpadm, sexo.Sexo, manceboUnico.Turno, "", "EditalIncorporacaoPorProvincia");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), dataManc);

                        #endregion

                    }
                    else if (reportName.Trim() == "EstatisticaIncorporacaoPorEspecial".Trim())
                    {
                        #region Estatistica Incorporacao Por Especialidade

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var dataManc = dictionary["dataManc"];
                        var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);

                        var manceboUnico = mancList[0];

                        var sexo = GetSexo(dictionary["delegado"].Trim()).Result;
                        report = CreateReport(manceboUnico.Prprov, sexo.Sexo, "EstatisticaIncorporacaoPorEspecial");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), dataManc);
                        #endregion

                    }
                    else if (reportName.Trim() == "ListaMancebosInaptos".Trim())
                    {
                        #region Lista Mancebos Inaptos
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var dataManc = dictionary["dataManc"];
                        var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);

                        var manceboUnico = mancList[0];

                        var sexo = GetSexo(dictionary["delegado"].Trim()).Result;
                        report = CreateReport(manceboUnico.Cprm, sexo.Sexo, "ListaMancebosInaptos");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), dataManc);
                        #endregion

                    }
                    else if (reportName.Trim() == "DeclaracaoNoActualSistema".Trim())
                    {
                        #region Declaracao No Actual Sistema

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        
                        var nim = dictionary["nim"];
                        var nome = dictionary["nome"];
                        var idade = Convert.ToInt32(dictionary["idade"]);
                        var situacao = dictionary["situacao"];
                        var designacaoEnt = dictionary["designacaoEnt"];
                        var destino = dictionary["destino"];
                        var login = dictionary["login"];
                        var nomeUtlizador = dictionary["nomeUtlizador"];
                        var tipoDestino = dictionary["tipoDestino"];

                        var mpl = new ManceboPcsList();
                        var usuar = mpl.GetDetalheDelegado(login);
                        var nimMancebo = Convert.ToInt64(nim);
                        var localchave = mpl.GetManceboChave(nimMancebo);


                        report = CreateReportDeclaracao(usuar.Username, usuar.Sexo, usuar.NivelAcademico, usuar.SelMilitar, usuar.Patente, designacaoEnt, situacao, nim, nome, "", "", "", destino, usuar.Cprm, idade, localchave, login, nomeUtlizador, tipoDestino, "DeclaracaoNoActualSistema",1);

                        #endregion
                    }else if (reportName.Trim() == "DeclaracaoNoAntigoSistema".Trim())
                    {
                        #region Declaracao No Antigo Sistema
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        var nim = dictionary["nim"];
                        var nome = dictionary["nome"];
                        var idade = Convert.ToInt32(dictionary["idade"]);
                        var situacao = dictionary["situacao"];
                        var designacaoEnt = dictionary["designacaoEnt"];
                        var destino = dictionary["destino"];
                        var login = dictionary["login"];
                        var nomeUtlizador= dictionary["nomeUtlizador"];
                        var tipoDestino = dictionary["tipoDestino"];

                        var mpl = new ManceboPcsList();
                        var usuar = mpl.GetDetalheDelegado(login);

                        report = CreateReportDeclaracao(usuar.Username, usuar.Sexo, usuar.NivelAcademico, usuar.SelMilitar, usuar.Patente, designacaoEnt, situacao, nim, nome, "", "", "", destino, usuar.Cprm, idade, "", login, nomeUtlizador, tipoDestino, "DeclaracaoNoAntigoSistema", 0);
                        #endregion
                    }
                    else if (reportName.Trim() == "OutraDeclaracao".Trim())
                    {
                        #region Outra Declaracao
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var nome = dictionary["nome"];
                        var pai = dictionary["pai"];
                        var mae = dictionary["mae"];
                        var dataNasc = dictionary["dataNasc"];
                        var idade = Convert.ToInt32(dictionary["idade"]);
                        var situacao = dictionary["situacao"];
                        var designacaoEnt = dictionary["designacaoEnt"];
                        var destino = dictionary["destino"];
                        var login = dictionary["login"];
                        var nomeUtlizador = dictionary["nomeUtlizador"];

                        var mpl = new ManceboPcsList();
                        var usuar = mpl.GetDetalheDelegado(login);

                        report = CreateReportDeclaracao(usuar.Username, usuar.Sexo, usuar.NivelAcademico, usuar.SelMilitar, usuar.Patente, designacaoEnt, situacao, "", nome,pai,mae,dataNasc, destino, usuar.Cprm, idade, "", login, nomeUtlizador,"", "OutraDeclaracao", 3);
                        #endregion
                    }
                    else if (reportName.Trim() == "ControlarUtilizadorLista".Trim())
                    {
                        #region Controlar Utilizador Lista
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var data = dictionary["dataRegisto"];

                        var dataRegisto = Convert.ToDateTime(data);
                        var cotador = dictionary["cotador"]!.Trim();
                        var descricaoEvento = dictionary["descricaoEvento"]!.Trim();

                        var qryLogin = $"select login,username,cprm from usuar where userchave='{dictionary["userchave"]!.Trim()}'";
                        var login = _manceboRepository.GetDataTable(qryLogin).Result;
                        var qCriou = login.Rows[0].Field<string>("login");
                        var nomeUtilizador = login.Rows[0].Field<string>("username");
                        var cprm = login.Rows[0].Field<string>("cprm");

                        var periodo = string.Empty;
                        if (descricaoEvento.Trim() == "Inserir FIRM".Trim())
                        {
                            periodo = $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataRegisto:yyyy/MM/dd}') and convert(datetime,'{dataRegisto:yyyy/MM/dd}')";
                            qry = $@"select top {cotador} *  from mancebo where lTrim(rTrim(qcriou))='{qCriou.Trim()}' and {periodo}";
                        }
                        else if (descricaoEvento.Trim() == "Inserir PCS".Trim())
                        {
                            periodo = $"convert(datetime, convert(varchar(10), p.qadatahora, 102)) between convert(datetime,'{dataRegisto:yyyy/MM/dd}') and convert(datetime,'{dataRegisto:yyyy/MM/dd}')";
                            qry = $@"select top {cotador} * from mancebo m join pics p on m.mancchave=p.mancchave where {periodo}  and lTrim(rTrim(p.qalterou))='{qCriou}'";
                        }


                        var mancDt = _manceboRepository.GetDataTable(qry).Result;

                        if (mancDt.Rows.Count > 0)
                        {
                            report = CreateReportControloUser(dataRegisto, nomeUtilizador, cprm, descricaoEvento, "ControlarUtilizadorLista");
                            report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                        }

                        #endregion
                    }
                    else if (reportName.Trim() == "ControlarUtilizador".Trim())
                    {
                        #region Controlar Utilizador
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var controlo = dictionary["obsevacao"]!.Trim();
                        var drm = dictionary["drm"]!.Trim();
                        var dataInicio = Convert.ToDateTime(dictionary["dataInicio"]);
                        var dataFim = Convert.ToDateTime(dictionary["dataFim"]);
                        var intervalo = Convert.ToBoolean(dictionary["intervalo"]);

                        var qryLogin = $"select login,username,cprm from usuar where userchave='{dictionary["userchave"]!.Trim()}'";
                        var login = _manceboRepository.GetDataTable(qryLogin).Result;
                        var qCriou = login.Rows[0].Field<string>("login");
                        var nomeUtilizador = login.Rows[0].Field<string>("username");
                        var cprm = login.Rows[0].Field<string>("cprm");
                        var periodo = string.Empty;

                        if (controlo.Trim() == "Inserir FIRM".Trim())
                        {
                            periodo = intervalo ? $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')" : $"convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{dataInicio:yyyy/MM/dd}')";
                            qry = $@"select '' as obsevacao,count(qcriou) as contador,CONVERT(date,qcdatahora,103) as data  from mancebo where {periodo} and lTrim(rTrim(qcriou))='{qCriou!.Trim()}' and situacao='Pronto a Classificar' group by CONVERT(date,qcdatahora,103) order by data";
                        }
                        else if (controlo.Trim() == "Inserir PCS".Trim())
                        {
                            periodo = intervalo ? $"convert(datetime, convert(varchar(10), p.qadatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')" : $"convert(datetime, convert(varchar(10), p.qadatahora, 102)) = convert(datetime,'{dataInicio:yyyy/MM/dd}')";
                            qry = $@"select '' as obsevacao,count(p.qalterou) as contador,CONVERT(date,p.qadatahora,103) as data  from mancebo m join pics p on m.mancchave=p.mancchave where {periodo} and situacao in ('Pronto a Incorporar','Inapto','Aguarda Classificação') and lTrim(rTrim(p.qalterou))='{qCriou!.Trim()}' group by CONVERT(date,p.qadatahora,103) order by data";
                        }

                        var mancDt = _manceboRepository.GetDataTable(qry).Result;

                        if (mancDt.Rows.Count > 0)
                        {
                            report = CreateReportUserControlo(cprm, nomeUtilizador, dataInicio, dataFim, "ControlarUtilizador");
                            report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                        }
                        #endregion
                    }else if (reportName.Trim() == "MapaEstatistico")
                    {
                        #region Mapa Estatistico
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        var cprm = dictionary["cprm"]!.Trim();
                        var situacao = dictionary["situacao"]!.Trim();
                        var tipoGraf = dictionary["tipoGraf"]!.Trim();
                        var dataInicio = Convert.ToDateTime(dictionary["dataInicio"]);
                        var dataFim = Convert.ToDateTime(dictionary["dataFim"]);
                        var listProv = dictionary["listProv"];
                        report = CreateReportMapaGrafico(cprm, situacao, tipoGraf, dataInicio, dataFim, listProv, "MapaEstatistico");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), listProv);

                        #endregion
                    }
                    else if (reportName.Trim() == "MapaEstatisticoGeralCPRM")
                    {
                        #region Mapa Estatistico Geral dos CPRM
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var cprm = dictionary["cprm"]!.Trim();
                        var situacao = dictionary["situacao"]!.Trim();
                        var tipoGraf = dictionary["tipoGraf"]!.Trim();
                        var dataInicio = Convert.ToDateTime(dictionary["dataInicio"]);
                        var dataFim = Convert.ToDateTime(dictionary["dataFim"]);
                        var listProv = dictionary["listProv"];
                        situacao = "Mapa Estatístico Geral de Recrutamento e Mobilização";
                        report = CreateReportMapaGrafico(cprm, situacao, tipoGraf,dataInicio,dataFim,"","MapaEstatisticoGeralCPRM");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), listProv);

                        #endregion
                    }
                    else if (reportName.Trim() == "Desmobilizado")
                    {
                        #region Desmobilizado
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var cprm = dictionary["cprm"];
                        var dataDesmInicio = Convert.ToDateTime(dictionary["dataDesmInicio"]);
                        var dataDesmFim = Convert.ToDateTime(dictionary["dataDesmFim"]);
                        var dataManc = dictionary["dataMancebo"];
                        //var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                        report = CreateReportDesm(cprm, dataDesmInicio, dataDesmFim, "Desmobilizado");
                        report.DataSource = CreateObjectDataSource(reportName.Trim(), dataManc);
                        #endregion
                    }



                    report.RequestParameters = false;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        report.SaveLayoutToXml(ms);
                        return ms.ToArray();
                    }

                }
            }
            catch (Exception ex)
            {
                //throw new DevExpress.XtraReports.Web.ClientControls.FaultException(
                //    "Could not get report data.", ex);
               
                if (ex.InnerException!=null)
                {
                    throw new DevExpress.XtraReports.Web.ClientControls.FaultException(
                        "Erro: "+ex.Message + "/n  " + ex.InnerException.Message, ex);
                }
                else
                {
                    throw new DevExpress.XtraReports.Web.ClientControls.FaultException("Erro: "+ex.Message, ex);
                }

            }
            throw new DevExpress.XtraReports.Web.ClientControls.FaultException(
                string.Format("Could not find report '{0}'.", url));
        }

        


        public override Dictionary<string, string> GetUrls()
        {
            return Directory.GetFiles(_reportDirectory, "*" + FileExtension)
                                     .Select(Path.GetFileNameWithoutExtension)
                                     .Union(ReportsFactory.Reports.Select(x => x.Key))
                                     .ToDictionary<string, string>(x => x);
        }
        public override void SetData(XtraReport report, string url)
        {
            if (!IsWithinReportsFolder(url, _reportDirectory))
                throw new DevExpress.XtraReports.Web.ClientControls.FaultException("Invalid report name.");
            report.SaveLayoutToXml(Path.Combine(_reportDirectory, url + FileExtension));
        }
        public override string SetNewData(XtraReport report, string defaultUrl)
        {
            SetData(report, defaultUrl);
            return defaultUrl;
        }



        #region ListaMancebosProntoClassificar
        private XtraReport CreateReport(string cprm, string sexo, string origem)
        {
            if (origem.Trim() == "ListaMancebosProntoClassificar".Trim())
            {
                var report = new RelatotioListaMancebosProntoClassificar();
                report.ImprimirMancebosProntoClassificar(cprm, sexo, _hostingEnvironment);
                return report;
            }
            else if (origem.Trim() == "ListaMancebosProntoIncorporar".Trim())
            {
                var report = new RelatotioListaMancebosProntoIncorporar();
                report.ImprimirMancebosProntoIncorporar(cprm, sexo, _hostingEnvironment);
                return report;
            }
            else if (origem.Trim() == "EstatisticaIncorporacaoPorEspecial")
            {
                var report = new RelatotioEstatisticaIncorporacao();
                report.ImprimirEstatisticaIncorporacao(cprm, sexo, _hostingEnvironment);
                return report;
            }
            else if (origem.Trim() == "ListaMancebosInaptos")
            {
                var report = new RelatotioListaMancebosInaptos();
                report.ImprimirMancebosInaptos(cprm, sexo, _hostingEnvironment);
                return report;
            }
            else if (origem.Trim() == "ListaMancebosInaptos")
            {
                var report = new RelatotioListaMancebosInaptos();
                report.ImprimirMancebosInaptos(cprm, sexo, _hostingEnvironment);
                return report;
            }
            else
            {
                return null;
            }
        }


        private XtraReport CreateReportDesm(string cprm,DateTime dataDesmInicio, DateTime dataDesmFim, string origem)
        { if (origem.Trim() == "Desmobilizado")
            {
                var report = new RelatorioManceboDesmobilizado();
                report.ImprimirListaDesmobilizado(cprm, dataDesmInicio, dataDesmFim, _hostingEnvironment);
                return report;
            }
            else
            {
                return null;
            }
        }
        #region Mapas e graficos

        private XtraReport CreateReportMapaGrafico(string cprm,string situacao, string tipoGraf,DateTime dataInicio,DateTime dataFim,string listProv, string origem)
        {
            
            if (origem.Trim() == "MapaEstatistico".Trim())
            {
                var report = new MapaEstatisticoEstadoMancebo();
                report.ImprimirEstatManceboEstado(cprm, situacao, tipoGraf, dataInicio, dataFim,listProv, _hostingEnvironment);
                return report;
            }else if (origem.Trim() == "MapaEstatisticoGeralCPRM".Trim())
            {
                var report = new MapaEstatisticoGeralCprm();
                report.ImprimirMapaEstatGeralCprm(cprm,situacao,tipoGraf,dataInicio,dataFim,_hostingEnvironment);
                return report;
            }
            else
            {
                return null;
            }
        }

        #endregion

        #region ControloUser
        private XtraReport CreateReportControloUser(DateTime dataRegisto, string nomeUtilizador, string cprm, string descricaoEvento, string origem)
        {
            if (origem.Trim() == "ControlarUtilizadorLista".Trim())
            {
                var report = new RelatorioManceboRestrito();
                report.ImprimirControloDadosManceboRegistado(dataRegisto, nomeUtilizador, cprm, descricaoEvento, _hostingEnvironment);
                return report;
            }
            else
            {
                return null;
            }
        }

        private XtraReport CreateReportUserControlo(string cprm, string nomeUtilizador, DateTime dataInicio, DateTime dataFim, string origem)
        {
            if (origem.Trim() == "ControlarUtilizador".Trim())
            {
                var report = new RelatorioControlUtilizadorSistema();
                report.ImprimirControlUtilizadorSistema(cprm, nomeUtilizador, dataInicio, dataFim, _hostingEnvironment);
                return report;
            }
            else
            {
                return null;
            }
        }
        #endregion
        private XtraReport CreateReportDeclaracao(string nDelegado, string delegadoSexo, string delegadoNivelAcad, bool militar, string patente, string desigEntidade, string sit, string nim, string nome,string pai,string mae,string dataNasc, string destino, string cprmDec, int idade, string localchave, string login,string nomeUtlizador,string tipoDestino, string origem,int actualSistemaOrigem)
        {
                #region Opcoes de Declaracoes
                

                #region Tipo de Declaracao 

                if (idade < 36)
                {

                    if (!string.IsNullOrEmpty(sit) && sit == @"Compelido")
                    {
                        Fonte = 1;
                    }
                    else if (!string.IsNullOrEmpty(sit) && sit == @"Refratario")
                    {
                        Fonte = 2;
                    }
                    if (idade < 18 && !string.IsNullOrEmpty(sit) && sit == "Menor de Idade" && actualSistemaOrigem == 3)
                    {
                        Fonte = 5;

                    }
                    else if (!string.IsNullOrEmpty(sit) && sit == "Estrangeiro" && actualSistemaOrigem == 3)
                    {
                        if (idade < 18)
                        {
                            Fonte = 6;
                        }
                        else if (idade >= 18 || idade <= 35)
                        {
                            Fonte = 6;
                        }

                    }
                    else
                    {
                        Fonte = 3;
                    }
                }
                else
                {

                    if (actualSistemaOrigem == 3 && !string.IsNullOrEmpty(sit) && sit.Trim() == "Maior de Idade".Trim())
                    {
                        Fonte = 4;
                    }
                    else if (!string.IsNullOrEmpty(sit) && sit == "Estrangeiro".Trim() && actualSistemaOrigem == 3)
                    {
                        Fonte = 6;
                    }
                    else
                    {
                        Fonte = 4;
                    }
                }

                #endregion


                #region Numero da Declaracao
                var mpl = new ManceboPcsList();
                var localizacaoCprm = mpl.GetLocalizacaoCprm(cprmDec);
                var num = mpl.GetNumeroDeclaracao(cprmDec);


                var declaracaoNo = Convert.ToInt32(num) + 1;
                string declaracaoNumber;

                if (declaracaoNo.ToString().Length < 2)
                {
                    declaracaoNumber = "000" + declaracaoNo;
                }
                else if (declaracaoNo.ToString().Length < 3)
                {
                    declaracaoNumber = "00" + declaracaoNo;
                }
                else if (declaracaoNo.ToString().Length < 4)
                {
                    declaracaoNumber = "0" + declaracaoNo;
                }
                else
                {
                    declaracaoNumber = declaracaoNo.ToString();
                }


                #endregion
                #region Numero Provincial da Declaracao

                var cod = num;

                var codDeclaracaoSobRegisto = Convert.ToInt32(cod) + 1;
                string declaracaoNrSobRegisto;
                if (codDeclaracaoSobRegisto.ToString().Length < 2)
                {
                    declaracaoNrSobRegisto = "000" + codDeclaracaoSobRegisto;
                }
                else if (codDeclaracaoSobRegisto.ToString().Length < 3)
                {
                    declaracaoNrSobRegisto = "00" + codDeclaracaoSobRegisto;
                }
                else if (codDeclaracaoSobRegisto.ToString().Length < 4)
                {
                    declaracaoNrSobRegisto = "0" + codDeclaracaoSobRegisto;
                }
                else
                {
                    declaracaoNrSobRegisto = codDeclaracaoSobRegisto.ToString();
                }

                #endregion

                var dataEmissao = DateTime.Now.ToString("dd/MM/yyyy");

                switch (Fonte)
                {
                    case 1:
                        try
                        {
                            #region Declaracao de compilido
                            Declaracao = "é considerado compelido";
                            var numeroDeclaracao = declaracaoNumber + "/" + DateTime.Now.ToString("yy");
                            var report = new RelatotioDeclaracaoCompelido();
                            report.ImprimirDeclaracaoCompelido(nim, nome, desigEntidade + ":", dataEmissao, cprmDec, destino, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao, delegadoSexo,
                                delegadoNivelAcad, militar, patente, cprmDec, nomeUtlizador, _hostingEnvironment);
                            mpl.DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 1, destino, "Declaração de Compelido", cprmDec,nome,pai,mae,dataNasc,sit, localchave, login, actualSistemaOrigem);
                            return report;

                            #endregion
                        }
                        catch (Exception ex)
                        {
                            return null;
                        }
                        break;
                    case 2:
                        try
                        {
                            #region Declaracao de refratario

                            Declaracao = "é considerado refractário";
                            var numeroDeclaracao = declaracaoNumber + "/" + DateTime.Now.ToString("yy");

                            var report = new RelatotioDeclaracaoRefratario();
                            report.ImprimirDeclaracaoRefratario(nim, nome, desigEntidade + ":", dataEmissao, cprmDec, destino, numeroDeclaracao, localizacaoCprm,
                                nDelegado, Declaracao, delegadoSexo, delegadoNivelAcad, militar, patente, cprmDec, nomeUtlizador, _hostingEnvironment);
                            mpl.DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 2, destino, "Declaração de Refractário", cprmDec, nome, pai, mae, dataNasc, sit, localchave, login, actualSistemaOrigem);
                            return report;

                            #endregion
                        }
                        catch (Exception ex)
                        {
                            return null;
                        }

                        break;
                    case 3:
                        try
                        {
                            #region Declaracao de emprego
                            Declaracao = "Regularizada";
                            var numeroDeclaracao = declaracaoNumber + "/" + DateTime.Now.ToString("yy");
                            var nrDeclaracaoProvincial = declaracaoNrSobRegisto + "/" + DateTime.Now.ToString("yy");

                            if (!string.IsNullOrEmpty(tipoDestino) && tipoDestino == "Escola")
                            {
                                var report = new RelatotioDeclaracaoEscola();
                                report.ImprimirDeclaracaoEscola(nim, nome, desigEntidade + ":",
                                    dataEmissao, cprmDec, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao, delegadoSexo,
                                    delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, nrDeclaracaoProvincial, cprmDec, nomeUtlizador, _hostingEnvironment);
                                mpl.DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, codDeclaracaoSobRegisto, nrDeclaracaoProvincial,
                                    3, destino, "Declaração de Emprego", cprmDec, nome, pai, mae, dataNasc, sit, localchave, login, actualSistemaOrigem);
                                return report;
                            }
                            else
                            {
                                var report = new RelatotioDeclaracaoEmprego();
                                report.ImprimirDeclaracaoEmprego(nim, nome, desigEntidade + ":",
                                    dataEmissao, cprmDec, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao, delegadoSexo,
                                    delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, nrDeclaracaoProvincial, cprmDec, nomeUtlizador, _hostingEnvironment);
                                mpl.DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, codDeclaracaoSobRegisto, nrDeclaracaoProvincial,
                                    3, destino, "Declaração de Emprego", cprmDec, nome, pai, mae, dataNasc, sit, localchave, login, actualSistemaOrigem);
                                return report;
                            }






                            #endregion
                    }
                    catch (Exception ex)
                        {
                            return null;
                        }

                        break;
                    case 4:
                        try
                        {
                            #region Declaracao de Maior de Idade
                            Declaracao = "Regularizada";
                            var numeroDeclaracao = declaracaoNumber + "/" + DateTime.Now.ToString("yy");

                            var report = new RelatotioDeclaracaoMaiorIdades();
                            var test = 0;

                            report.ImprimirDeclaracaoMaiorIdades(nim, nome, desigEntidade + ":",
                                dataEmissao, cprmDec, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao, delegadoSexo,
                                delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, cprmDec, nomeUtlizador, _hostingEnvironment);
                            mpl.DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 4, destino,   "Declaração de Maior de Idade", cprmDec, nome, pai, mae, dataNasc, sit, localchave, login, actualSistemaOrigem);
                            return report;

                            #endregion
                        }
                        catch (Exception ex)
                        {
                            return null;
                        }

                        break;
                    case 5:
                        try
                        {
                            #region Declaracao de Menor de Idade
                            Declaracao = "Regularizada";
                            var numeroDeclaracao = declaracaoNumber + "/" + DateTime.Now.ToString("yy");

                            var report = new RelatotioDeclaracaoMenorIdades();
                            report.ImprimirDeclaracaoMenorIdades(nim, nome, desigEntidade + ":",
                                dataEmissao, cprmDec, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao, delegadoSexo,
                                delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, cprmDec, nomeUtlizador, _hostingEnvironment);
                            mpl.DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 5, destino,"Declaração de Menor de Idade", cprmDec, nome, pai, mae, dataNasc, sit, localchave, login, actualSistemaOrigem);
                            return report;

                            #endregion
                        }
                        catch (Exception ex)
                        {
                            return null;
                        }

                        break;
                    case 6:
                        try
                        {
                            #region Declaracao de Estrangeiro
                            Declaracao = "Regularizada";
                            var numeroDeclaracao = declaracaoNumber + "/" + DateTime.Now.ToString("yy");

                            var report = new RelatotioDeclaracaoEstrangeiro();
                            report.ImprimirDeclaracaoEstrangeiro(nim, nome, desigEntidade + ":",
                                dataEmissao, cprmDec, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao, delegadoSexo,
                                delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, cprmDec, nomeUtlizador, _hostingEnvironment);
                            mpl.DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 6, destino,"Declaração de Estrangeiro", cprmDec, nome, pai, mae, dataNasc, sit, localchave, login, actualSistemaOrigem);
                            return report;

                            #endregion
                        }
                        catch (Exception ex)
                        {
                            return null;
                        }

                        break;
                }

                #endregion
            

            return null;
        }


        private object CreateObjectDataSource(string reportName, string qry)
        {
            if (reportName.StartsWith("ListaMancebosProntoClassificar"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "ListaMancebosProntoClassificar";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "ListaMancebosProntoClassificar".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;

            }
            else if (reportName.StartsWith("ListaMancebosProntoIncorporar"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "ListaMancebosProntoIncorporar";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "ListaMancebosProntoIncorporar".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            else if (reportName.StartsWith("EditalIncorporacaoPorDistrito"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "EditalIncorporacaoPorDistrito";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "EditalIncorporacaoPorDistrito".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            else if (reportName.StartsWith("EditalIncorporacaoPorProvincia"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "EditalIncorporacaoPorProvincia";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "EditalIncorporacaoPorProvincia".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            else if (reportName.StartsWith("EstatisticaIncorporacaoPorEspecial"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "EstatisticaIncorporacaoPorEspecial";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "EstatisticaIncorporacaoPorEspecial".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            else if (reportName.StartsWith("ListaMancebosInaptos"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "ListaMancebosInaptos";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "ListaMancebosInaptos".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            else if (reportName.StartsWith("ControlarUtilizadorLista"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "ControlarUtilizadorLista";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "ControlarUtilizadorLista".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            if (reportName.StartsWith("ControlarUtilizador"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "ControlarUtilizador";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "ControlarUtilizador".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            if (reportName.StartsWith("MapaEstatistico"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "MapaEstatistico";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "MapaEstatistico".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            if (reportName.StartsWith("MapaEstatisticoGeralCPRM"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "MapaEstatisticoGeralCPRM";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "MapaEstatisticoGeralCPRM".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }

            if (reportName.StartsWith("Desmobilizado"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "Desmobilizado";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "Desmobilizado".Trim());
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            else
            {
                return null;
            }
        }


        #endregion

        #region EditalPCSPorDistrito

        private XtraReport CreateReportPcsDist(string cprm, string distrito, string postoAdministrativo, string delegadoSexo, string turno, string nivel, string origem)
        {
            if (origem.Trim() == "EditalPCSPorDistrito".Trim() || origem.Trim() == "EditalPCSPorProvincia".Trim())
            {
                var report = new RelatotioConvocacaoPcs();
                report.ImprimirConvocacaoMancebosPcs(cprm, distrito, postoAdministrativo, delegadoSexo, _hostingEnvironment);
                return report;
            }
            else if (origem.Trim() == "EditalIncorporacaoPorDistrito".Trim() || origem.Trim() == "EditalIncorporacaoPorProvincia".Trim())
            {
                var report = new RelatorioIncorporacao();
                report.ImprimirIncorporacao(cprm, distrito, postoAdministrativo, turno, nivel, delegadoSexo, _hostingEnvironment);
                return report;
            }
            else
            {
                return null;
            }
        }

        private object CreateObjectDataSourcePcsDist(string reportName, string qry)
        {
            if (reportName.Equals("EditalPCSPorDistrito") || reportName.Equals("EditalPCSPorProvincia"))
            {
                var param = reportName;
                var dataSource = new ObjectDataSource();
                dataSource.Name = param;
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), param);
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            else
            {
                return null;
            }
        }

        #endregion


        private async Task<Usuar> GetSexo(string delegado)
        {
            if (!string.IsNullOrEmpty(delegado))
            {
                var qry = $"select * from usuar where lTrim(rTrim(username)) ='{delegado.Trim()}'";
                var manc = await _usuarRepository.GetObject(qry);
                return manc;
            }
            else
            {
                return null;
            }
        }
    }

}

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using DevExpress.ClipboardSource.SpreadsheetML;
using DevExpress.Data.Browsing;
using DevExpress.DataAccess.ObjectBinding;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.Extensions;
using Microsoft.AspNetCore.Hosting;
using SGRMA.Api.Reports.DevReport.ControlRegistoUtilizador;
using SGRMA.Api.Reports.DevReport.ConvocacaoPCS;
using SGRMA.Api.Reports.DevReport.DadosRestritos;
using SGRMA.Api.Reports.DevReport.Declaracao;
using SGRMA.Api.Reports.DevReport.Incorporacao;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model;

namespace SGRMA.Api.Reports.Service
{
    public class CustomReportStorageWebExtension : ReportStorageWebExtension
    {
        readonly string _reportDirectory;
        const string FileExtension = ".repx";
        private readonly IGenericRepository<Mancebo> _manceboRepository;
        private readonly IGenericRepository<Prov> _provRepository;
        private readonly IGenericRepository<Dist> _distRepository;
        private readonly IGenericRepository<Pad> _padRepository;
        private IWebHostEnvironment _hostingEnvironment;
        public CustomReportStorageWebExtension(IWebHostEnvironment env, IGenericRepository<Mancebo> manceboRepository, IWebHostEnvironment hostingEnvironment, IGenericRepository<Prov> provRepository, IGenericRepository<Dist> distRepository, IGenericRepository<Pad> padRepository)
        {
            _manceboRepository = manceboRepository;
            _hostingEnvironment = hostingEnvironment;
            _provRepository = provRepository;
            _distRepository = distRepository;
            _padRepository = padRepository;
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
        private int contador = 0;
        private int contado = 0;
        private int contadorIncorp= 0;
        private int contadoIncorp = 0;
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
                        
                        var dataFim = new DateTime();
                        var dataInicio = Convert.ToDateTime(dictionary["dataRecencInicio"]);

                        if (!string.IsNullOrEmpty(dictionary["dataRecenFim"]))
                        {
                            dataFim = Convert.ToDateTime(dictionary["dataRecenFim"]);
                        }
                        

                        if (dictionary["sexo"] == @"Masculino")
                        {
                            cond += $" and sexo='M'";
                        }
                        else if (dictionary["sexo"] == @"Feminino")
                        {
                            cond += $" and sexo='F'";
                        }
                        else
                        {
                            cond += " ";
                        }

                        if (Convert.ToBoolean(dictionary["intervaloAnos"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";
                        }
                        else
                        {
                            cond  += $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) = '{dataInicio:yyyy/MM/dd}'";
                        }

                        cond += $" and cprm='{dictionary["cprm"].Trim()}' ORDER BY nome,prpadm";
                        qry = $"select nim,UPPER(nome) as nome,convert(varchar(10),datanasc,120) as datanasc,sexo,cprm,prprov, prdist,prpadm,prlocalid,situacao from mancebo where situacao='Pronto a Classificar' and prpadm <> ''" + cond;
                        var mancDt = _manceboRepository.GetDataTable(qry).Result;
                        if (mancDt.Rows.Count > 0)
                        {
                            var sexo = GetSexo(dictionary["delegado"].Trim());
                            report = CreateReport(dictionary["cprm"].Trim(), sexo, "ListaMancebosProntoClassificar");
                            report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                        }

                        #endregion

                    }
                    else if (reportName.Trim() == "EditalPCSPorDistrito".Trim())
                    {
                        #region Edital PCS Por Distrito
                        
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }


                        if (!string.IsNullOrEmpty(dictionary["prov"]))
                        {
                            cond += $" and pics.cprm='{dictionary["prov"].Trim()}'";
                        }

                        if (!string.IsNullOrEmpty(dictionary["dist"]))
                        {
                            cond += $" and pics.prdist='{dictionary["dist"].Trim()}'";
                        }

                        if (!string.IsNullOrEmpty(dictionary["postoadmin"]))
                        {
                            cond += $" and pics.prpadm='{dictionary["postoadmin"].Trim()}'";
                        }

                        if (!string.IsNullOrEmpty(dictionary["localid"]))
                        {
                            cond += $" and pics.prlocalid='{dictionary["localid"].Trim()}'";
                        }

                        if (dictionary["sexo"] == @"Masculino")
                        {
                            cond += $" and sexo='M'";
                        }
                        else if (dictionary["sexo"] == @"Feminino")
                        {
                            cond += $" and sexo='F'";
                        }
                        else
                        {
                            cond += " ";
                        }
                        
                        var dataApresInicio = Convert.ToDateTime(dictionary["dataApresInicio"]);
                        var dataApresFim = Convert.ToDateTime(dictionary["dataApresFim"]);
                        var periodo = string.Empty;

                        if (Convert.ToBoolean(dictionary["intervaloAnos"]))
                        {
                            periodo = $"convert(datetime, convert(varchar(10), datapres, 102)) between convert(datetime,'{dataApresInicio:yyyy/MM/dd}') and convert(datetime,'{dataApresFim:yyyy/MM/dd}')";
                        }
                        else if(!string.IsNullOrEmpty(dictionary["dataApresInicio"]))
                        {
                            periodo = $"convert(datetime, convert(varchar(10), datapres, 102)) = convert(datetime,'{dataApresInicio:yyyy/MM/dd}')";
                        }

                        var condicao = cond + $" and {periodo} ORDER BY (pics.nome)";
                        qry = $"select  centro,situacao,pics.cprm, UPPER(pics.nome) as nome,pics.nim,datanasc,datapres,pics.prpadm,mancebo.sexo,mancebo.prprov,mancebo.prdist,mancebo.prlocalid from pics join mancebo on mancebo.mancchave=pics.mancchave where centro=0 and situacao='Conscrito'" + condicao;
                        
                        var mancDt = _manceboRepository.GetDataTable(qry).Result;
                        var sexo = GetSexo(dictionary["delegado"].Trim());
                        if (mancDt.Rows.Count > 0)
                        {

                            report = CreateReportPcsDist(dictionary["prov"], dictionary["dist"], dictionary["postoadmin"], sexo, "","", "EditalPCSPorDistrito");
                            report.DataSource = CreateObjectDataSourcePcsDist(reportName.Trim(), qry);
                        }

                        #endregion

                    }
                    else if (reportName.Trim() == "EditalPCSPorProvincia".Trim())
                    {
                        #region Edital PCS Por Provincia

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        if (!string.IsNullOrEmpty(dictionary["prov"]))
                        {
                            if (dictionary["prov"].Contains("Zamb"))
                            {
                                cond += $" and pics.cprm='Zambezia'";
                            }
                            else
                            {
                                cond += $" and pics.cprm='{dictionary["prov"].Trim()}'";
                            }
                            
                        }

                        if (dictionary["sexo"] == @"Masculino")
                        {
                            cond += $" and sexo='M'";
                        }
                        else if (dictionary["sexo"] == @"Feminino")
                        {
                            cond += $" and sexo='F'";
                        }
                        else
                        {
                            cond += " ";
                        }

                        var sexo = GetSexo(dictionary["delegado"].Trim());
                        var sexoDelegado = sexo;
                        var sexoMancebo = dictionary["sexo"];
                        var delegado = dictionary["delegado"]!.Trim();
                         

                        var periodo = string.Empty;
                        var dataApresInicio = Convert.ToDateTime(dictionary["dataApresInicio"]);
                        var dataApresFim = Convert.ToDateTime(dictionary["dataApresFim"]);

                        contado = Convert.ToInt32(dictionary["contador"]);

                        if (Convert.ToBoolean(dictionary["intervaloAnos"]))
                        {
                            periodo = $"convert(datetime, convert(varchar(10), datapres, 102)) between convert(datetime,'{dataApresInicio:yyyy/MM/dd}') and convert(datetime,'{dataApresFim:yyyy/MM/dd}')";
                        }
                        else if(!string.IsNullOrEmpty(dictionary["dataApresInicio"]))
                        {
                            periodo = $"convert(datetime, convert(varchar(10), datapres, 102)) = convert(datetime,'{dataApresInicio:yyyy/MM/dd}')";
                        }

                        if (!string.IsNullOrEmpty(dictionary["prov"]))
                        {
                            var qry1 = $"select provchave from prov where descricao='{dictionary["prov"].Trim()}'";
                            var provchaveDt = _provRepository.GetDataTable(qry1).Result;
                            if (provchaveDt.Rows.Count > 0)
                            {
                                for (int i = 0; i < provchaveDt.Rows.Count; i++)
                                {
                                    var qry2 = $"select distchave,descricao from dist where provchave='{provchaveDt.Rows[i]["provchave"].ToString()!.Trim()}'";
                                    var distritoDt = _distRepository.GetDataTable(qry2).Result;
                                    if (distritoDt.Rows.Count > 0)
                                    {
                                        for (int k = 0; k < distritoDt.Rows.Count; k++)
                                        {
                                            var qry3 = $"select padchave,pad from pad where distchave='{distritoDt.Rows[k]["distchave"].ToString()!.Trim()}'";
                                            var postoAdminDt = _padRepository.GetDataTable(qry3).Result;
                                            if (postoAdminDt.Rows.Count > 0)
                                            {
                                                for (int j = 0; j < postoAdminDt.Rows.Count; j++)
                                                {
                                                    string edital = "Edital de Provas de Classificação e Selecção Por Província";

                                                    var condicao = cond + $" and pics.prdist='{distritoDt.Rows[k]["descricao"].ToString()!.Trim()}' and pics.prpadm='{postoAdminDt.Rows[j]["pad"].ToString()!.Trim()}' and {periodo}  ORDER BY (pics.nome)";
                                                    qry = $"select  centro,situacao,pics.cprm, UPPER(pics.nome) as nome,pics.nim,datanasc,datapres,pics.prpadm from pics join mancebo on mancebo.mancchave=pics.mancchave where centro=0 and situacao='Conscrito'" + condicao;
                                                    var mancDt = _manceboRepository.GetDataTable(qry).Result;


                                                    var mpl = new ManceboPcsList();
                                                    var valor= mpl.GetSelectedReport(edital,reportName,dictionary["prov"], distritoDt.Rows[k]["descricao"].ToString()!.Trim(), postoAdminDt.Rows[j]["pad"].ToString()!.Trim(),delegado, sexoDelegado, sexoMancebo, dataApresInicio, dataApresFim, contado,"");


                                                    
                                                    if (contado==0 && valor==0)
                                                    {
                                                        if (mancDt.Rows.Count > 0)
                                                        {
                                                            report = CreateReportPcsDist(dictionary["prov"], distritoDt.Rows[k]["descricao"].ToString()!.Trim(), postoAdminDt.Rows[j]["pad"].ToString()!.Trim(), sexo,"","", "EditalPCSPorProvincia");
                                                            report.DataSource = CreateObjectDataSourcePcsDist(reportName.Trim(), qry);
                                                            report.RequestParameters = false;

                                                            using (MemoryStream ms = new MemoryStream())
                                                            {
                                                                report.SaveLayoutToXml(ms);
                                                                Relatorio = ms.ToArray();
                                                            }

                                                            contador = contador + 0;

                                                            var manceboPcsList = new ManceboPcsList();
                                                            manceboPcsList.GravarReport(edital,Relatorio, contador, condicao,  reportName.Trim(), dictionary["prov"], distritoDt.Rows[k]["descricao"].ToString()!.Trim(), postoAdminDt.Rows[j]["pad"].ToString()!.Trim(), delegado, sexoDelegado, sexoMancebo, dataApresInicio.ToString("yyyy/MM/dd"), dataApresFim.ToString("yyyy/MM/dd"),"","","");
                                                            contador++;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        var manceboPcsList = new ManceboPcsList();
                                                        var relatorioDto=manceboPcsList.GetAllReport(contado, reportName.Trim(),dataApresInicio.ToString("yyyy/MM/dd"),dataApresFim.ToString("yyyy/MM/dd"),"","","");
                                                        qry = null;
                                                        qry = $"select  centro,situacao,pics.cprm, UPPER(pics.nome) as nome,pics.nim,datanasc,datapres,pics.prpadm from pics join mancebo on mancebo.mancchave=pics.mancchave where centro=0 and situacao='Conscrito'"+ relatorioDto.Condicao;
                                                        var manceboDt = _manceboRepository.GetDataTable(qry).Result;
                                                        report = CreateReportPcsDist(relatorioDto.Prov, relatorioDto.Dist, relatorioDto.Pad, relatorioDto.SexoDelegado,"","", "EditalPCSPorProvincia");
                                                        report.DataSource = CreateObjectDataSourcePcsDist(relatorioDto.ReportName, qry);
                                                        report.RequestParameters = false; 

                                                    }
                                                    
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                    }
                    else if (reportName.Trim() == "ListaMancebosProntoIncorporar".Trim())
                    {
                        #region Lista Mancebos Pronto Incorporar 

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        if (!string.IsNullOrEmpty(dictionary["cprm"]))
                        {
                            cond += $" and m.cprm='{dictionary["cprm"].Trim()}'";
                        }

                        if (dictionary["sexo"] == @"Masculino")
                        {
                            cond += $" and sexo='M'";
                        }
                        else if (dictionary["sexo"] == @"Feminino")
                        {
                            cond += $" and sexo='F'";
                        }
                        else
                        {
                            cond += " ";
                        }

                        
                        var dataRecenInicio = Convert.ToDateTime(dictionary["dataRecenInicio"]);
                        var dataRecenFim = Convert.ToDateTime(dictionary["dataRecenFim"]);
                        

                        if (Convert.ToBoolean(dictionary["intervaloAnos"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), p.qcdatahora, 102)) between convert(datetime,'{dataRecenInicio:yyyy/MM/dd}') and convert(datetime,'{dataRecenFim:yyyy/MM/dd}')";
                        }
                        else if (!string.IsNullOrEmpty(dictionary["dataRecenInicio"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), p.qcdatahora, 102)) = convert(datetime,'{dataRecenInicio:yyyy/MM/dd}')";
                        }

                        

                        qry = "select m.nim,UPPER(m.nome) as nome,convert(varchar(10),datanasc,120) as datanasc,niveltec,sexo,m.cprm,m.prprov, m.prdist,m.prpadm,m.prlocalid,situacao from mancebo m inner join pics p on m.mancchave=p.mancchave where situacao='Pronto a Incorporar'" + cond;

                        var mancDt = _manceboRepository.GetDataTable(qry).Result;
                        if (mancDt.Rows.Count > 0)
                        {
                            var sexo = GetSexo(dictionary["delegado"].Trim());
                            report = CreateReport(dictionary["cprm"].Trim(), sexo, "ListaMancebosProntoIncorporar");
                            report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                        }
                        #endregion
                    }
                    else if (reportName.Trim() == "EditalIncorporacaoPorDistrito".Trim())
                    {
                        #region Edital Incorporacao Por Distrito

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        var teste = dictionary;
                        var teste1 = dictionary.Count;

                        if (!string.IsNullOrEmpty(dictionary["cprm"]))
                        {
                            cond += $" and pics.cprm='{dictionary["cprm"].Trim()}'";
                        }

                        if (!string.IsNullOrEmpty(dictionary["dist"])) 
                        {
                            cond += $" and pics.prdist='{dictionary["dist"].Trim()}'";
                        }

                        if (!string.IsNullOrEmpty(dictionary["postoadmin"]))
                        {
                            cond += $" and pics.prpadm='{dictionary["postoadmin"].Trim()}'";
                        }

                        if (!string.IsNullOrEmpty(dictionary["localid"]))
                        {
                            cond += $" and pics.prlocalid='{dictionary["localid"].Trim()}'";
                        }

                        if (!string.IsNullOrEmpty(dictionary["turno"]))
                        {
                            cond += $" and turno='{dictionary["turno"].Trim()}'";
                        }

                        if (dictionary["sexo"] == @"Masculino")
                        {
                            cond += $" and sexo='M'";
                        }
                        else if (dictionary["sexo"] == @"Feminino")
                        {
                            cond += $" and sexo='F'";
                        }
                        else
                        {
                            cond += " ";
                        }

                        if (!string.IsNullOrEmpty(dictionary["nivelAcademico"]))
                        {
                            if (dictionary["nivelAcademico"].Trim() == "NIVEL BASICO".Trim())
                            {
                                cond += " and niveltec in ('5ª Classe','6ª Classe','7ª Classe','8ª Classe','9ª Classe','10ª Classe','11ª Classe')";
                            }
                            else
                            {
                                cond += $" and niveltec='{dictionary["nivelAcademico"].Trim()}'";
                            }
                        }

                        var dataIncorpInicio = Convert.ToDateTime(dictionary["dataIncorpInicio"]);
                        var dataIncorpFim = Convert.ToDateTime(dictionary["dataIncorpFim"]);

                        if (Convert.ToBoolean(dictionary["intervaloAnos"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), anoincorp, 102)) >= convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), anoincorp, 102)) <= convert(datetime,'{dataIncorpFim:yyyy/MM/dd}')";
                        }
                        else if (!string.IsNullOrEmpty(dictionary["dataIncorpInicio"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), anoincorp, 102)) = convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}')";
                        }

                        if (!string.IsNullOrEmpty(dictionary["destino"]))
                        {
                            cond += $" and destino='{dictionary["destino"].Trim()}'";
                        }
                        
                        qry = $"select situacao, pics.nim,UPPER(pics.nome) as nome,pics.cprm,pics.prpadm,cibm,UPPER(destino) as destino,turno,mpadm,mlocalid,morquart,morncasa,pics.especialdad from mancebo inner join pics on mancebo.mancchave=pics.mancchave where centro=1 and situacao='Alistado'" + cond;

                        var mancDt = _manceboRepository.GetDataTable(qry).Result;
                        if (mancDt.Rows.Count > 0)
                        {
                            var sexo = GetSexo(dictionary["delegado"].Trim());  
                            report = CreateReportPcsDist(dictionary["cprm"].Trim(), dictionary["dist"], dictionary["postoadmin"], sexo,"","", "EditalIncorporacaoPorDistrito");
                            report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                        }
                        #endregion
                    }
                    else if (reportName.Trim() == "EditalIncorporacaoPorProvincia".Trim())
                    {
                        #region Edital Incorporacao Por Provincia

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }


                        if (!string.IsNullOrEmpty(dictionary["cprm"]))
                        {
                            if (dictionary["cprm"].Contains("Zamb"))
                            {
                                cond += $" and pics.cprm='Zambezia'";
                            }
                            else
                            {
                                cond += $" and pics.cprm='{dictionary["cprm"].Trim()}'";
                            }

                        }

                        if (dictionary["sexo"] == @"Masculino")
                        {
                            cond += $" and sexo='M'";
                        }
                        else if (dictionary["sexo"] == @"Feminino")
                        {
                            cond += $" and sexo='F'";
                        }
                        else
                        {
                            cond += " ";
                        }

                        if (!string.IsNullOrEmpty(dictionary["nivelAcademico"]))
                        {
                            if (dictionary["nivelAcademico"].Trim() == "NIVEL BASICO".Trim())
                            {
                                cond += " and niveltec in ('5ª Classe','6ª Classe','7ª Classe','8ª Classe','9ª Classe','10ª Classe','11ª Classe')";
                            }
                            else
                            {
                                cond += $" and niveltec='{dictionary["nivelAcademico"].Trim()}'";
                            }
                        }

                        if (!string.IsNullOrEmpty(dictionary["turno"]))
                        {
                            cond += $" and turno='{dictionary["turno"].Trim()}'";
                        }

                        if (!string.IsNullOrEmpty(dictionary["destino"]))
                        {
                            cond += $" and destino='{dictionary["destino"].Trim()}'";
                        }

                        var sexo = GetSexo(dictionary["delegado"].Trim());
                        var sexoDelegado = sexo;
                        var sexoMancebo = dictionary["sexo"];
                        var delegado = dictionary["delegado"]!.Trim();


                        var periodo = string.Empty;
                        var dataIncorpInicio = Convert.ToDateTime(dictionary["dataIncorpInicio"]);
                        var dataIncorpFim = Convert.ToDateTime(dictionary["dataIncorpFim"]);

                        contadoIncorp = Convert.ToInt32(dictionary["contadoIncorp"]);

                        if (Convert.ToBoolean(dictionary["intervaloAnos"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), anoincorp, 102)) >= convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), anoincorp, 102)) <= convert(datetime,'{dataIncorpFim:yyyy/MM/dd}')";
                        }
                        else if (!string.IsNullOrEmpty(dictionary["dataIncorpInicio"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), anoincorp, 102)) = convert(datetime,'{dataIncorpInicio:yyyy/MM/dd}')";
                        }

                        if (!string.IsNullOrEmpty(dictionary["cprm"]))
                        {
                            var qry1 = $"select provchave from prov where descricao='{dictionary["cprm"].Trim()}'";
                            var provchaveDt = _provRepository.GetDataTable(qry1).Result;
                            if (provchaveDt.Rows.Count > 0)
                            {
                                for (int i = 0; i < provchaveDt.Rows.Count; i++)
                                {
                                    var qry2 = $"select distchave,descricao from dist where provchave='{provchaveDt.Rows[i]["provchave"].ToString()!.Trim()}'";
                                    var distritoDt = _distRepository.GetDataTable(qry2).Result;
                                    if (distritoDt.Rows.Count > 0)
                                    {
                                        for (int k = 0; k < distritoDt.Rows.Count; k++)
                                        {
                                            var qry3 = $"select padchave,pad from pad where distchave='{distritoDt.Rows[k]["distchave"].ToString()!.Trim()}'";
                                            var postoAdminDt = _padRepository.GetDataTable(qry3).Result;
                                            if (postoAdminDt.Rows.Count > 0)
                                            {
                                                for (int j = 0; j < postoAdminDt.Rows.Count; j++)
                                                {
                                                    string edital = "Edital de Convocacao Para Incorporação Por Província";

                                                    var condicao = cond + $" and pics.prdist='{distritoDt.Rows[k]["descricao"].ToString()!.Trim()}' and pics.prpadm='{postoAdminDt.Rows[j]["pad"].ToString()!.Trim()}' ORDER BY (pics.nome)";
                                                    qry = $"select situacao, pics.nim,UPPER(pics.nome) as nome,pics.cprm,pics.prpadm,cibm,UPPER(destino) as destino,turno,mpadm,mlocalid,morquart,morncasa,pics.especialdad from mancebo inner join pics on mancebo.mancchave=pics.mancchave where centro=1 and situacao='Alistado' {condicao}";
                                                    var mancDt = _manceboRepository.GetDataTable(qry).Result;

                                                    var mpl = new ManceboPcsList();
                                                    var valor = mpl.GetSelectedReport(edital, reportName, dictionary["cprm"], distritoDt.Rows[k]["descricao"].ToString()!.Trim(), postoAdminDt.Rows[j]["pad"].ToString()!.Trim(), delegado, sexoDelegado, sexoMancebo, dataIncorpInicio, dataIncorpFim, contadoIncorp, dictionary["turno"]!.Trim());
                                                    if (contadoIncorp == 0 && valor == 0)
                                                    {
                                                        if (mancDt.Rows.Count > 0)
                                                        {
                                                            report = CreateReportPcsDist(dictionary["cprm"], distritoDt.Rows[k]["descricao"].ToString()!.Trim(), postoAdminDt.Rows[j]["pad"].ToString()!.Trim(), sexo, dictionary["turno"].Trim(), dictionary["nivelAcademico"].Trim(), "EditalIncorporacaoPorProvincia");
                                                            report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                                                            report.RequestParameters = false;

                                                            using (MemoryStream ms = new MemoryStream())
                                                            {
                                                                report.SaveLayoutToXml(ms);
                                                                Relatorio = ms.ToArray();
                                                            }

                                                            contadorIncorp += 0;

                                                            var manceboPcsList = new ManceboPcsList();
                                                            manceboPcsList.GravarReport(edital, Relatorio, contadorIncorp, condicao, reportName.Trim(), dictionary["cprm"], distritoDt.Rows[k]["descricao"].ToString()!.Trim(), postoAdminDt.Rows[j]["pad"].ToString()!.Trim(), delegado, sexoDelegado, sexoMancebo, "", "", dataIncorpInicio.ToString("yyyy/MM/dd"), dataIncorpFim.ToString("yyyy/MM/dd"), dictionary["turno"]!.Trim());
                                                            contadorIncorp++;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        var manceboPcsList = new ManceboPcsList();
                                                        var relatorioDto = manceboPcsList.GetAllReport(contadoIncorp, reportName.Trim(), "", "", dataIncorpInicio.ToString("yyyy/MM/dd"), dataIncorpFim.ToString("yyyy/MM/dd"), dictionary["turno"]);
                                                        qry = null;
                                                        qry = $"select situacao, pics.nim,UPPER(pics.nome) as nome,pics.cprm,pics.prpadm,cibm,UPPER(destino) as destino,turno,mpadm,mlocalid,morquart,morncasa,pics.especialdad from mancebo inner join pics on mancebo.mancchave=pics.mancchave where centro=1 and situacao='Alistado'" + relatorioDto.Condicao;
                                                        var manceboDt = _manceboRepository.GetDataTable(qry).Result;
                                                        report = CreateReportPcsDist(relatorioDto.Prov, relatorioDto.Dist, relatorioDto.Pad, relatorioDto.SexoDelegado, dictionary["turno"]!.Trim(), dictionary["nivelAcademico"].Trim(), "EditalIncorporacaoPorProvincia");
                                                        //report = CreateReportPcsDist(dictionary["cprm"], distritoDt.Rows[k]["descricao"].ToString()!.Trim(), postoAdminDt.Rows[j]["pad"].ToString()!.Trim(), sexoDelegado, dictionary["turno"]!.Trim(), dictionary["nivelAcademico"].Trim(), "EditalIncorporacaoPorProvincia");
                                                        report.DataSource = CreateObjectDataSource(reportName!.Trim(), qry);
                                                        report.RequestParameters = false;
                                                    }

                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        #endregion

                    }
                    else if (reportName.Trim() == "EstatisticaIncorporacaoPorEspecial".Trim())
                    {
                        #region Estatistica Incorporacao Por Especialidade

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }


                        if (!string.IsNullOrEmpty(dictionary["cprm"]))
                        {
                            if (dictionary["cprm"].Contains("Zamb"))
                            {
                                cond += $" and pics.cprm='Zambezia'";
                            }
                            else
                            {
                                cond += $" and pics.cprm='{dictionary["cprm"].Trim()}'";
                            }

                        }

                        var sexo = GetSexo(dictionary["delegado"].Trim());
                        var delegado = dictionary["delegado"]!.Trim();
                        
                        var qcdatahoraInicio = Convert.ToDateTime(dictionary["qcdatahoraInicio"]);
                        var qcdatahoraFim = Convert.ToDateTime(dictionary["qcdatahoraFim"]);

                        if (Convert.ToBoolean(dictionary["intervaloAnos"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), pics.qcdatahora, 102)) >= convert(datetime,'{qcdatahoraInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), pics.qcdatahora, 102)) <= convert(datetime,'{qcdatahoraFim:yyyy/MM/dd}')";
                        }
                        else if (!string.IsNullOrEmpty(dictionary["qcdatahoraInicio"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), pics.qcdatahora, 102)) = convert(datetime,'{qcdatahoraInicio:yyyy/MM/dd}')";
                        }

                        var con = $"select pics.prprov,pics.prdist,pics.prpadm,pics.prlocalid, especialdad,iif(sexo='M',count(sexo),0) as Masculino, iif(sexo='F',count(sexo),0) as Feminino from mancebo join pics on mancebo.mancchave=pics.mancchave where centro=1 and situacao='Alistado' {cond} group by pics.prprov,pics.prdist,pics.prlocalid,pics.prpadm,especialdad,sexo";
                        qry = $"select  prprov,prdist,prpadm,prlocalid,especialdad,sum(Masculino) as Masculinos,sum(Feminino) as Femininos from({con}) as tmp group by  prprov,prdist,prlocalid,prpadm,especialdad";

                        var mancDt = _manceboRepository.GetDataTable(qry).Result;
                        if (mancDt.Rows.Count > 0)
                        {
                            report = CreateReport(dictionary["cprm"].Trim(), sexo, "EstatisticaIncorporacaoPorEspecial");
                            report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                        }


                        #endregion

                    }
                    else if (reportName.Trim() == "ListaMancebosInaptos".Trim())
                    {
                        #region Lista Mancebos Inaptos
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        if (!string.IsNullOrEmpty(dictionary["cprm"]))
                        {
                            if (dictionary["cprm"].Contains("Zamb"))
                            {
                                cond += $" and cprm='Zambezia'";
                            }
                            else
                            {
                                cond += $" and cprm='{dictionary["cprm"].Trim()}'";
                            }

                        }

                        if (dictionary["sexo"] == @"Masculino")
                        {
                            cond += $" and sexo='M'";
                        }
                        else if (dictionary["sexo"] == @"Feminino")
                        {
                            cond += $" and sexo='F'";
                        }
                        else
                        {
                            cond += " ";
                        }
                        
                        var sexoDelegado = GetSexo(dictionary["delegado"].Trim());
                        var delegado = dictionary["delegado"]!.Trim();

                        var qcdatahoraInicio = Convert.ToDateTime(dictionary["qcdatahoraInicio"]);
                        var qcdatahoraFim = Convert.ToDateTime(dictionary["qcdatahoraFim"]);

                        if (Convert.ToBoolean(dictionary["intervaloAnos"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) >= convert(datetime,'{qcdatahoraInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), qcdatahora, 102)) <= convert(datetime,'{qcdatahoraFim:yyyy/MM/dd}')";
                        }
                        else if (!string.IsNullOrEmpty(dictionary["qcdatahoraInicio"]))
                        {
                            cond += $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{qcdatahoraInicio:yyyy/MM/dd}')";
                        }

                         qry = $"select nim,UPPER(nome) as nome,convert(varchar(10),datanasc,120) as datanasc,sexo,cprm,prprov, prdist,prpadm,prlocalid,situacao from mancebo where situacao='Inapto'" + cond;

                         var mancDt = _manceboRepository.GetDataTable(qry).Result;
                         if (mancDt.Rows.Count > 0)
                         {
                             report = CreateReport(dictionary["cprm"].Trim(), sexoDelegado, "ListaMancebosInaptos");
                             report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                         }

                        #endregion

                    }else if (reportName.Trim() == "DeclaracaoNoActualSistema".Trim())
                    {
                        #region Declaracao No Actual Sistema

                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }

                        var nim = dictionary["nim"];
                        var nome = dictionary["nome"];
                        var dataNasc = Convert.ToDateTime(dictionary["dataNasc"]);
                        var pai = dictionary["pai"];
                        var mae = dictionary["mae"];
                        var situacao = dictionary["situacao"];
                        var utilizadorSist = dictionary["utilizadorSist"];
                        var delegado = dictionary["delegado"];
                        var designacaoEnt = dictionary["designacaoEnt"];
                        var destino = dictionary["destino"];
                        var login= dictionary["login"];

                        var anoNascimento = dataNasc.Date.Year;
                        var anoActual = DateTime.Now.Date.Year;
                        var idade = anoActual - anoNascimento;

                        var mpl = new ManceboPcsList();
                        var usuar = mpl.GetDetalheDelegado(utilizadorSist);
                        var nimMancebo = Convert.ToInt64(nim);
                        var localchave = mpl.GetManceboChave(nimMancebo);

                       
                        report = CreateReportDeclaracao(usuar.Username, usuar.Sexo,usuar.NivelAcademico,usuar.SelMilitar,usuar.Patente,designacaoEnt, situacao,nim,nome,destino,usuar.Cprm, idade, localchave, login, "DeclaracaoNoActualSistema");
                        
                        #endregion
                    }else if (reportName.Trim() == "ControlarUtilizadorLista".Trim())
                    {
                        #region Controlar Utilizador Lista
                        foreach (string parameterName in parameters.AllKeys)
                        {
                            dictionary.Add(parameterName, parameters.Get(parameterName));
                        }
                        

                        
                        var dataRegisto = Convert.ToDateTime(dictionary["dataRegisto"]);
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
                            qry =$@"select top {cotador} *  from mancebo where lTrim(rTrim(qcriou))='{qCriou.Trim()}' and {periodo}";
                        }
                        else if (descricaoEvento.Trim() == "Inserir PCS".Trim())
                        {
                            //periodo = $"convert(datetime, convert(varchar(10), qadatahora, 102)) between convert(datetime,'{dataRegisto:yyyy/MM/dd}') and convert(datetime,'{dataRegisto:yyyy/MM/dd}')";
                            periodo = $"convert(datetime, convert(varchar(10), p.qadatahora, 102)) between convert(datetime,'{dataRegisto:yyyy/MM/dd}') and convert(datetime,'{dataRegisto:yyyy/MM/dd}')";
                            //qry = $"select top {cotador} * from mancebo where qcriou ='{qCriou.Trim()}' and {periodo}";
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

                        var qryLogin = $"select login,username,cprm from usuar where userchave='{dictionary["userchave"]!.Trim()}'";
                        var login = _manceboRepository.GetDataTable(qryLogin).Result;
                        var qCriou = login.Rows[0].Field<string>("login");
                        var nomeUtilizador = login.Rows[0].Field<string>("username");
                        var cprm = login.Rows[0].Field<string>("cprm");

                        if (controlo.Trim() == "Inserir FIRM".Trim())
                        {
                            var periodo = $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";
                            qry = $@"select '' as obsevacao,count(qcriou) as contador,CONVERT(date,qcdatahora,103) as data  from mancebo where {periodo} and lTrim(rTrim(qcriou))='{qCriou!.Trim()}' and situacao='Pronto a Classificar' group by CONVERT(date,qcdatahora,103) order by data";
                        }
                        else if (controlo.Trim() == "Inserir PCS".Trim())
                        {
                            var periodo = $"convert(datetime, convert(varchar(10), p.qadatahora, 102)) between convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime,'{dataFim:yyyy/MM/dd}')";
                            qry = $@"select '' as obsevacao,count(p.qalterou) as contador,CONVERT(date,p.qadatahora,103) as data  from mancebo m join pics p on m.mancchave=p.mancchave where {periodo} and situacao in ('Pronto a Incorporar','Inapto','Aguarda Classificação') and lTrim(rTrim(p.qalterou))='{qCriou!.Trim()}' group by CONVERT(date,p.qadatahora,103) order by data";
                        }

                        var mancDt = _manceboRepository.GetDataTable(qry).Result;

                        if (mancDt.Rows.Count > 0)
                        {
                            report = CreateReportUserControlo(cprm, nomeUtilizador, dataInicio, dataFim, "ControlarUtilizador");
                            report.DataSource = CreateObjectDataSource(reportName.Trim(), qry);
                        }
                        #endregion
                    }



                    //foreach (string parameterName in parameters.AllKeys)
                    //{
                    //    report.Parameters[parameterName].Value = Convert.ChangeType(
                    //        parameters.Get(parameterName), report.Parameters[parameterName].Type);
                    //}


                    if (contado > 0)
                    {
                        report.RequestParameters = false;

                        var manceboPcsList = new ManceboPcsList();
                        manceboPcsList.EditEditalPcsPorProvincia(contado,reportName);

                        using (MemoryStream ms = new MemoryStream())
                        {
                            report.SaveLayoutToXml(ms);
                            return ms.ToArray();
                        }
                        
                    }
                    else if (contado == 0  && reportName.Trim() == "EditalPCSPorProvincia".Trim())
                    {
                        var manceboPcsList = new ManceboPcsList();
                        contador = contado;
                        manceboPcsList.EditEditalPcsPorProvincia(0,reportName);
                        return manceboPcsList.GetReport(0, reportName);
                    }
                    else if (contadoIncorp > 0)
                    {
                        report.RequestParameters = false;

                        var manceboPcsList = new ManceboPcsList();
                        manceboPcsList.EditEditalPcsPorProvincia(contadoIncorp, reportName);

                        using (MemoryStream ms = new MemoryStream())
                        {
                            report.SaveLayoutToXml(ms);
                            return ms.ToArray();
                        }
                    }
                    else if (contadoIncorp == 0 && reportName.Trim() == "EditalIncorporacaoPorProvincia".Trim())
                    {
                        var manceboPcsList = new ManceboPcsList();
                        contador = contado;
                        manceboPcsList.EditEditalPcsPorProvincia(0,reportName);
                        return manceboPcsList.GetReport(0, reportName);
                    }
                    else 
                    {

                        report.RequestParameters = false;

                        using (MemoryStream ms = new MemoryStream())
                        {
                            report.SaveLayoutToXml(ms);
                            return ms.ToArray();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw new DevExpress.XtraReports.Web.ClientControls.FaultException(
                    "Could not get report data.", ex);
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
        private XtraReport CreateReport(string cprm,string sexo,string origem)
        {
            if (origem.Trim()== "ListaMancebosProntoClassificar".Trim())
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
            }else if (origem.Trim() == "EstatisticaIncorporacaoPorEspecial")
            {
                var report = new RelatotioEstatisticaIncorporacao();
                report.ImprimirEstatisticaIncorporacao(cprm, sexo, _hostingEnvironment);
                return report;
            }else if (origem.Trim() == "ListaMancebosInaptos")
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

        #region ControloUser
        private XtraReport CreateReportControloUser(DateTime dataRegisto,string nomeUtilizador,string cprm,string descricaoEvento, string origem)
        {
            if (origem.Trim()== "ControlarUtilizadorLista".Trim())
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

        private XtraReport CreateReportUserControlo(string cprm,string nomeUtilizador,DateTime dataInicio,DateTime dataFim, string origem)
        {
            if (origem.Trim() == "ControlarUtilizador".Trim())
            {
                var report = new RelatorioControlUtilizadorSistema();
                report.ImprimirControlUtilizadorSistema(cprm,nomeUtilizador,dataInicio,dataFim, _hostingEnvironment);
                return report;
            }
            else
            {
                return null;
            }
        }
        #endregion
        private XtraReport CreateReportDeclaracao(string nDelegado,string delegadoSexo,string delegadoNivelAcad,bool militar,string patente, string desigEntidade, string sit, string nim, string nome, string destino, string cprmDec, int idade,string localchave,string login, string origem)
        {
            if (origem.Trim() == "DeclaracaoNoActualSistema".Trim())
            {
                #region Opcoes de Declaracoes

                var actualSistemaOrigem = 1;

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
                    //if (idade < 18 && !string.IsNullOrEmpty(sit) && sit == "Menor de Idade" && actualSistemaOrigem == 3)
                    //{
                    //    Fonte = 5;

                    //}
                    //else if (!string.IsNullOrEmpty(sit) && sit == "Estrangeiro" && actualSistemaOrigem == 3)
                    //{
                    //    if (idade < 18)
                    //    {
                    //        Fonte = 6;
                    //    }
                    //    else if (idade >= 18 || idade <= 35)
                    //    {
                    //        Fonte = 6;
                    //    }

                    //}
                    else
                    {
                        Fonte = 3;
                    }
                }
                else
                {

                    //if (actualSistemaOrigem == 3 && !string.IsNullOrEmpty(sit) && sit.Trim() == "Maior de Idade".Trim())
                    //{
                    //    Fonte = 4;
                    //}
                    //else if (!string.IsNullOrEmpty(sit) && sit == "Estrangeiro".Trim() && actualSistemaOrigem == 3)
                    //{
                    //    Fonte = 6;
                    //}
                    //else
                    //{
                        Fonte = 4;
                    //}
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
                            report.ImprimirDeclaracaoCompelido(nim, nome, desigEntidade + ":", dataEmissao, cprmDec,destino, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao, delegadoSexo,
                                delegadoNivelAcad, militar, patente, cprmDec,_hostingEnvironment);
                            //DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 1, destino, "Declaração de Compelido", cprmDec, actualSistemaOrigem);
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
                                nDelegado, Declaracao, delegadoSexo, delegadoNivelAcad, militar, patente, cprmDec,_hostingEnvironment);
                            //DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 2, destino, "Declaração de Refractário", cprmDec, actualSistemaOrigem);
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
                            
                            var report = new RelatotioDeclaracaoEmprego();
                            report.ImprimirDeclaracaoEmprego(nim, nome, desigEntidade + ":",
                                dataEmissao, cprmDec, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao,delegadoSexo,
                                delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, nrDeclaracaoProvincial, cprmDec,_hostingEnvironment);
                            mpl.DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, codDeclaracaoSobRegisto, nrDeclaracaoProvincial,
                                3, destino, "Declaração de Emprego", cprmDec, localchave, login, actualSistemaOrigem);
                            return report;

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
                            report.ImprimirDeclaracaoMaiorIdades(nim, nome, desigEntidade + ":",
                                dataEmissao, cprmDec, numeroDeclaracao, localizacaoCprm, nDelegado, Declaracao, delegadoSexo,
                                delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, cprmDec,_hostingEnvironment);
                            //DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 4, destino,
                            //    "Declaração de Maior de Idade", cprmDec, actualSistemaOrigem);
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
                                delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, cprmDec,_hostingEnvironment);
                            //DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 5, destino,
                            //    "Declaração de Menor de Idade", cprmDec, actualSistemaOrigem);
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
                                delegadoNivelAcad, destino.ToUpper().Trim(), militar, patente, cprmDec,_hostingEnvironment);
                            //DeclaracaoEmissao(declaracaoNo, numeroDeclaracao, 0, "", 6, destino,
                            //    "Declaração de Estrangeiro", cprmDec, actualSistemaOrigem);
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
            }
            else
            {
                return null;
            }

            return null;
        }


        private object CreateObjectDataSource(string reportName,string qry)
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

            }else if (reportName.StartsWith("ListaMancebosProntoIncorporar"))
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
            }else if (reportName.StartsWith("EditalIncorporacaoPorDistrito"))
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
            } else if (reportName.StartsWith("EstatisticaIncorporacaoPorEspecial"))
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
            }else if (reportName.StartsWith("ListaMancebosInaptos"))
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
            else
            {
                return null;
            }
        }
        
        
        #endregion

        #region EditalPCSPorDistrito

        private XtraReport CreateReportPcsDist(string cprm, string distrito, string postoAdministrativo, string delegadoSexo,string turno,string nivel, string origem)
        {
            if (origem.Trim()== "EditalPCSPorDistrito".Trim() || origem.Trim() == "EditalPCSPorProvincia".Trim())
            {
                var report = new RelatotioConvocacaoPcs();
                report.ImprimirConvocacaoMancebosPcs(cprm, distrito, postoAdministrativo, delegadoSexo, _hostingEnvironment);
                return report;
            }
            else if (origem.Trim() == "EditalIncorporacaoPorDistrito".Trim() || origem.Trim() == "EditalIncorporacaoPorProvincia".Trim())
            {
                var report = new RelatorioIncorporacao();
                report.ImprimirIncorporacao(cprm, distrito, postoAdministrativo, turno, nivel,delegadoSexo, _hostingEnvironment);
                return report;
            }
            else
            {
                return null;
            }
        }
        
        private object CreateObjectDataSourcePcsDist(string reportName, string qry)
        {
            if (reportName.StartsWith("EditalPCSPorDistrito"))
            {
                var dataSource = new ObjectDataSource();
                dataSource.Name = "EditalPCSPorDistrito";
                dataSource.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "EditalPCSPorDistrito");
                dataSource.Parameters.Add(parameter2);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
            else if (reportName.StartsWith("EditalPCSPorProvincia"))
            {
                var dataSource2 = new ObjectDataSource();
                dataSource2.Name = "EditalPCSPorProvincia";
                dataSource2.DataSource = typeof(ManceboPcsList);
                var parameter1 = new Parameter("qry", typeof(string), qry);
                dataSource2.Parameters.Add(parameter1);
                var parameter2 = new Parameter("origem", typeof(string), "EditalPCSPorProvincia");
                dataSource2.Parameters.Add(parameter2);
                dataSource2.Constructor = ObjectConstructorInfo.Default;
                dataSource2.DataMember = "GetData";
                return dataSource2;
            }

            else
            {
                return null;
            }
        }

        #endregion

        #region EditalPCSPorProvincia



        #endregion

        #region ListaMancebosProntoIncorporar



        #endregion

        #region EditalIncorporacaoPorDistrito



        #endregion

        #region EditalIncorporacaoPorProvincia



        #endregion

        #region EstatisticaIncorporacaoPorEspecial



        #endregion

        #region ListaMancebosInaptos



        #endregion


        private string GetSexo(string delegado)
        {
            if (!string.IsNullOrEmpty(delegado))
            {
                var qry = $"select * from usuar where username='{delegado.Trim()}'";
                var mancDt = _manceboRepository.GetDataTable(qry).Result;
                var sexo = mancDt.Rows[0].Field<string>("sexo");
                return sexo;
            }
            else
            {
                return "";
            }
        }
    }

}

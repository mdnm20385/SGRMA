using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class DashBoardService : IDashBoardService
    {
        private readonly IGenericRepository<Mancebo> _manceboRepository;

        public DashBoardService(IGenericRepository<Mancebo> manceboRepository)
        {
            _manceboRepository = manceboRepository;
        }

        public async Task<DashBoardDto> Resumo()
        {
            var dashBoardDto = new DashBoardDto();
            return dashBoardDto;
        }

        #region Utilizador e Chefe da reparticao
        public async Task<DashBoardDto> GetSituacaoManceboUsers(string login)
        {
            try
            {
                var qryTotalFirm = $"select count(*) as total from mancebo where situacao='Pronto a Classificar' and lTrim(rTrim(qcriou))='{login.Trim()}'";
                var qryTotalProntoIncorp = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Pronto a Incorporar' and m.qalterou='{login.Trim()}'";
                var qryTotalAc = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Aguarda Classificação' and m.qalterou='{login.Trim()}'";
                var qryInapto = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Inapto' and m.qalterou='{login.Trim()}'";
                var firmDt = await _manceboRepository.GetDataTable(qryTotalFirm);
                var prontoIncorpDt = await _manceboRepository.GetDataTable(qryTotalProntoIncorp);
                var acDt = await _manceboRepository.GetDataTable(qryTotalAc);
                var inaptoDt = await _manceboRepository.GetDataTable(qryInapto);

                var dashBoard = new DashBoardDto();
                dashBoard.TotalFirm = !string.IsNullOrEmpty(firmDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(firmDt.Rows[0]["total"].ToString()) : 0;
                dashBoard.TotalProntoIncorp = !string.IsNullOrEmpty(prontoIncorpDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(prontoIncorpDt.Rows[0]["total"].ToString()) : 0;
                dashBoard.TotalAc = !string.IsNullOrEmpty(acDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(acDt.Rows[0]["total"].ToString()) : 0;
                dashBoard.TotalInapto = !string.IsNullOrEmpty(inaptoDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(inaptoDt.Rows[0]["total"].ToString()) : 0;
                return dashBoard;

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<DashBoardDto>> GetMapaSituacaoManceboUsers(string login)
        {
            try
            {
                var dashBoardList = new List<DashBoardDto>();

                var table = new DataTable();
                table.Clear();
                table.Columns.Add("diaSemana", typeof(string));
                table.Columns.Add("dataSemana", typeof(string));
                table.Columns.Add("contador", typeof(string));
                table.Rows.Clear();

                var dayDateDt = GetDayDate();
                foreach (var dr in dayDateDt.AsEnumerable())
                {
                    var contador = await GetMaceboSituacao(login, dr["dataSemana"].ToString());
                    table.Rows.Add(dr["diaSemana"].ToString(), dr["dataSemana"].ToString(), contador);
                }

                dashBoardList = GetDayDateList(table);


                return dashBoardList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
        #endregion

        #region Reserva Territorial
        public async Task<DashBoardDto> GetSituacaoManceboReservas(string cprm)
        {
            try
            {
                var qryTotalRi = $"select count(*) as total from mancebo where lTrim(rTrim(situacao))='Recruta Incorporado' and lTrim(rTrim(cprm))='{cprm.Trim()}'";
                var qryTotalDesm = $"select count(*) as total from mancebo where lTrim(rTrim(situacao))='Desmobilizado' and cprm='{cprm.Trim()}'";
                var riDt = await _manceboRepository.GetDataTable(qryTotalRi);
                var desmDt = await _manceboRepository.GetDataTable(qryTotalDesm);

                var dashBoard = new DashBoardDto();
                dashBoard.TotalRi = !string.IsNullOrEmpty(riDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(riDt.Rows[0]["total"].ToString()) : 0;
                dashBoard.TotalDesm = !string.IsNullOrEmpty(desmDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(desmDt.Rows[0]["total"].ToString()) : 0;
                return dashBoard;

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<DashBoardDto>> GetMapaSituacaoManceboReservas(string cprm)
        {
            try
            {
                var qry = $"select YEAR(Anodesmobilizacao) as anoDesm,count(*) as contador from mancebo  where lTrim(rTrim(situacao))='Desmobilizado' and lTrim(rTrim(cprm))<>'' and lTrim(rTrim(cprm))='{cprm.Trim()}' group by YEAR(Anodesmobilizacao)";
                var responseDt = await _manceboRepository.GetDataTable(qry);
                var demobList = GetCprmListReserv(responseDt);
                return demobList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        

        #endregion

        #region Admin
        public async Task<DashBoardDto> GetSituacaoManceboAdmins()
        {
            try
            {
                return await GetSituacaoManceboGeral();
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        private async Task<DashBoardDto> GetSituacaoManceboGeral()
        {
            var qryTotalFirm = "select count(*) as total from mancebo where situacao='Pronto a Classificar'";
            var qryTotalProntoIncorp = "select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Pronto a Incorporar' and m.cprm<>''";
            var qryTotalAc = "select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Aguarda Classificação' and m.cprm<>''";
            var qryInapto = "select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Inapto' and m.cprm<>''";
            var firmDt = await _manceboRepository.GetDataTable(qryTotalFirm);
            var prontoIncorpDt = await _manceboRepository.GetDataTable(qryTotalProntoIncorp);
            var acDt = await _manceboRepository.GetDataTable(qryTotalAc);
            var inaptoDt = await _manceboRepository.GetDataTable(qryInapto);

            var dashBoard = new DashBoardDto();
            dashBoard.TotalFirm = !string.IsNullOrEmpty(firmDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(firmDt.Rows[0]["total"].ToString()) : 0;
            dashBoard.TotalProntoIncorp = !string.IsNullOrEmpty(prontoIncorpDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(prontoIncorpDt.Rows[0]["total"].ToString()): 0;
            dashBoard.TotalAc = !string.IsNullOrEmpty(acDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(acDt.Rows[0]["total"].ToString()): 0;
            dashBoard.TotalInapto = !string.IsNullOrEmpty(inaptoDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(inaptoDt.Rows[0]["total"].ToString()): 0;
            return dashBoard;
        }

        public async Task<List<DashBoardDto>> GetMapaSituacaoManceboPcAdmins()
        {
            try
            {
                return await GetMapaSituacaoManceboGeral();
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<DashBoardDto>> GetMapaSituacaoManceboPcsAdmin()
        {
            try
            {
                var qryPi = "select m.cprm,count(*) as contador from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Pronto a Incorporar' and m.cprm<>'' group by m.cprm";
                var piDt = await _manceboRepository.GetDataTable(qryPi);
                var qryAc = "select m.cprm,count(*) as contador from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Aguarda Classificação' and m.cprm<>'' group by m.cprm";
                var acDt = await _manceboRepository.GetDataTable(qryAc);
                var qryIp = "select m.cprm,count(*) as contador from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Inapto' and m.cprm<>'' group by m.cprm";
                var ipDt = await _manceboRepository.GetDataTable(qryIp);
                var qryProv = "select codprov,descricao as cprm from prov";
                var provDt = await _manceboRepository.GetDataTable(qryProv);

                var resultTable = SumDataTable(piDt, acDt, ipDt);
                var resultJoin = JoinDataTables(resultTable, provDt);
                var provList = GetCprmList(resultJoin);
                var provOrderBy= provList.OrderBy(x => x.Codprov).ToList();
                return provOrderBy;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }


        public async Task<List<DashBoardDto>> GetMapaSituacaoManceboFirmPcsAdmin()
        {
            try
            {
                var qryPc = "select cprm,count(*) as contador from mancebo  where situacao='Pronto a Classificar' and cprm<>'' group by cprm";
                var responseDt = await _manceboRepository.GetDataTable(qryPc);

                var qryPi = "select m.cprm,count(*) as contador from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Pronto a Incorporar' and m.cprm<>'' group by m.cprm";
                var piDt = await _manceboRepository.GetDataTable(qryPi);
                var qryAc = "select m.cprm,count(*) as contador from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Aguarda Classificação' and m.cprm<>'' group by m.cprm";
                var acDt = await _manceboRepository.GetDataTable(qryAc);
                var qryIp = "select m.cprm,count(*) as contador from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Inapto' and m.cprm<>'' group by m.cprm";
                var ipDt = await _manceboRepository.GetDataTable(qryIp);
                var qryProv = "select codprov,descricao as cprm from prov";
                var provDt = await _manceboRepository.GetDataTable(qryProv);

                var resultTable = SumDataTable(piDt, acDt, ipDt);
                var resultJoin = JoinDataTables(resultTable, provDt);

                var firmDt = responseDt;
                var pcsDt = resultJoin;


                var firmPcs = FirmPcs(firmDt, pcsDt);
                var resultJoin2 = JoinDataTables2(firmPcs, provDt);
                var result=GetCprmList2(resultJoin2);
                var resultOrderby = result.OrderBy(x => x.Codprov).ToList();

                return resultOrderby;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

       

        private DataTable FirmPcs(DataTable firmDt, DataTable pcsDt)
        {
            var table = new DataTable();
            table.Clear();
            table.Columns.Add("cprm", typeof(string));
            table.Columns.Add("contador", typeof(string));
            table.Columns.Add("firmPcs", typeof(string));
            table.Rows.Clear();

            foreach (var dr in firmDt.AsEnumerable())
            {
                var cprm = dr["cprm"].ToString();
                var contador = dr["contador"].ToString();
                table.Rows.Add(cprm,contador,"FIRM");
            }
            foreach (var dr in pcsDt.AsEnumerable())
            {
                var cprm = dr["cprm"].ToString();
                var contador = dr["contador"].ToString();
                table.Rows.Add(cprm, contador, "PCS");
            }
            return table;
        }

        private DataTable JoinDataTables(DataTable resultTable, DataTable provDt)
        {
            var query =
                from row1 in resultTable.AsEnumerable()
                join row2 in provDt.AsEnumerable() on (string)row1["cprm"] equals (string)row2["cprm"]
                select new
                {
                    cprm = row1["cprm"],
                    contador = row1["contador"],
                    codprov = row2["codprov"]
                };

            var resultTable2 = new DataTable();
            resultTable2.Columns.Add("cprm", typeof(string));
            resultTable2.Columns.Add("contador", typeof(int));
            resultTable2.Columns.Add("codprov", typeof(int));

            foreach (var item in query)
            {
                resultTable2.Rows.Add(item.cprm, item.contador, item.codprov);
            }

            return resultTable2;
        }


        private DataTable JoinDataTables2(DataTable firmPcs, DataTable provDt)
        {
            var query =
                from row1 in firmPcs.AsEnumerable()
                join row2 in provDt.AsEnumerable() on (string)row1["cprm"] equals (string)row2["cprm"]
                select new
                {
                    cprm = row1["cprm"],
                    contador = row1["contador"],
                    firmPcs = row1["firmPcs"],
                    codprov = row2["codprov"],
                };

            var table = new DataTable();
            table.Columns.Add("cprm", typeof(string));
            table.Columns.Add("contador", typeof(int));
            table.Columns.Add("codprov", typeof(int));
            table.Columns.Add("firmPcs", typeof(string));
            foreach (var item in query)
            {
                table.Rows.Add(item.cprm, item.contador, item.codprov,item.firmPcs);
            }
            return table;
        }

        private DataTable SumDataTable(DataTable piDt, DataTable acDt, DataTable ipDt)
        {
            var table = new DataTable();
            table.Clear();
            table.Columns.Add("cprm", typeof(string));
            table.Columns.Add("contador", typeof(int));
            table.Rows.Clear();
            for (int i = 0; i < piDt.Rows.Count; i++)
            {
                var value1 = (int)piDt.Rows[i]["contador"];
                var value2 = (int)acDt.Rows[i]["contador"];
                var value3 = (int)ipDt.Rows[i]["contador"];
                var sum = value1 + value2+ value3;
                var cprm = piDt.Rows[i]["cprm"].ToString();
                table.Rows.Add(cprm, sum);
            }

            return table;
        }

        private async Task<List<DashBoardDto>> GetMapaSituacaoManceboGeral()
        {
            var qry ="select cprm,count(*) as contador from mancebo  where situacao='Pronto a Classificar' and cprm<>'' group by cprm";
            var responseDt = await _manceboRepository.GetDataTable(qry);
            var qryProv = "select codprov,descricao as cprm from prov";
            var provDt = await _manceboRepository.GetDataTable(qryProv);

            var resultJoin = JoinDataTables(responseDt, provDt);
            var provList = GetCprmList(resultJoin);
            var provOrderBy = provList.OrderBy(x => x.Codprov).ToList();
            return provOrderBy;
        }

        #endregion

        #region Delegado
        public async Task<DashBoardDto> GetSituacaoManceboDelegados(string cprm)
        {
            try
            {
                var qryTotalFirm = $"select count(*) as total from mancebo where situacao='Pronto a Classificar' and lTrim(rTrim(cprm))='{cprm.Trim()}'";
                var qryTotalProntoIncorp = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Pronto a Incorporar' and m.cprm='{cprm.Trim()}'";
                var qryTotalAc = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Aguarda Classificação' and m.cprm='{cprm.Trim()}'";
                var qryInapto = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Inapto' and m.cprm='{cprm.Trim()}'";
                var firmDt = await _manceboRepository.GetDataTable(qryTotalFirm);
                var prontoIncorpDt = await _manceboRepository.GetDataTable(qryTotalProntoIncorp);
                var acDt = await _manceboRepository.GetDataTable(qryTotalAc);
                var inaptoDt = await _manceboRepository.GetDataTable(qryInapto);

                var dashBoard = new DashBoardDto();
                dashBoard.TotalFirm = !string.IsNullOrEmpty(firmDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(firmDt.Rows[0]["total"].ToString()) : 0;
                dashBoard.TotalProntoIncorp = !string.IsNullOrEmpty(prontoIncorpDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(prontoIncorpDt.Rows[0]["total"].ToString()) : 0;
                dashBoard.TotalAc = !string.IsNullOrEmpty(acDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(acDt.Rows[0]["total"].ToString()) : 0;
                dashBoard.TotalInapto = !string.IsNullOrEmpty(inaptoDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(inaptoDt.Rows[0]["total"].ToString()) : 0;
                return dashBoard;

            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<DashBoardDto>> GetMapaSituacaoManceboDelegado(string cprm)
        {
            try
            {
                var dashBoardList = new List<DashBoardDto>();

                var table = new DataTable();
                table.Clear();
                table.Columns.Add("diaSemana", typeof(string));
                table.Columns.Add("dataSemana", typeof(string));
                table.Columns.Add("contador", typeof(string));
                table.Rows.Clear();

                var dayDateDt = GetDayDate();
                foreach (var dr in dayDateDt.AsEnumerable())
                {
                    var contador = await GetMaceboSituacaoDelegado(cprm, dr["dataSemana"].ToString());
                    table.Rows.Add(dr["diaSemana"].ToString(), dr["dataSemana"].ToString(), contador);
                }

                dashBoardList = GetDayDateList(table);


                return dashBoardList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        

        private async Task<object> GetMaceboSituacaoDelegado(string cprm, string dataSemana)
        {
            var data = $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{dataSemana:yyyy/MM/dd}')";
            var qry = $"select count(*) as total from mancebo where situacao='Pronto a Classificar' and lTrim(rTrim(cprm))='{cprm.Trim()}' {data}";
            var firmDt = await _manceboRepository.GetDataTable(qry);
            var result = !string.IsNullOrEmpty(firmDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(firmDt.Rows[0]["total"].ToString()) : 0;
            return result;
        }

        #endregion

        #region Recursos Humanos
        public async Task<DashBoardDto> GetSituacaoManceboRh()
        {
            try
            {
                return await GetSituacaoManceboGeral();
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<List<DashBoardDto>> GetMapaSituacaoManceboRh()
        {
            try
            {
                return await GetMapaSituacaoManceboGeral();
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
        #endregion

        private List<DashBoardDto> GetCprmListReserv(DataTable responseDt)
        {
            var desmList = new List<DashBoardDto>();
            foreach (var dr in responseDt.AsEnumerable())
            {
                var cprm = GetCprmReserv(dr);
                desmList.Add(cprm);
            }
            return desmList;
        }

        private DashBoardDto GetCprmReserv(DataRow dr)
        {
            var reserva = new DashBoardDto();
            reserva.AnoDesm = dr["anoDesm"].ToString();
            reserva.Contador = !string.IsNullOrEmpty(dr["contador"].ToString()) ? Convert.ToInt32(dr["contador"]) : 0;
            return reserva;
        }

        private List<DashBoardDto> GetCprmList(DataTable responseDt)
        {
            var provList = new List<DashBoardDto>();
            foreach (var dr in responseDt.AsEnumerable())
            {
                var cprm = GetCprm(dr);
                provList.Add(cprm);
            }
            return provList;
        }

        private DashBoardDto GetCprm(DataRow dr)
        {
            var cprm = new DashBoardDto();
            cprm.NomeProv = dr["cprm"].ToString();
            cprm.Contador = !string.IsNullOrEmpty(dr["contador"].ToString()) ? Convert.ToInt32(dr["contador"]) : 0;
            cprm.Codprov = !string.IsNullOrEmpty(dr["codprov"].ToString()) ? Convert.ToInt32(dr["codprov"]) : 0;
            return cprm;
        }

        private List<DashBoardDto> GetCprmList2(DataTable responseDt)
        {
            var provList = new List<DashBoardDto>();
            foreach (var dr in responseDt.AsEnumerable())
            {
                var cprm = GetCprm2(dr);
                provList.Add(cprm);
            }
            return provList;
        }
        private DashBoardDto GetCprm2(DataRow dr)
        {
            var cprm = new DashBoardDto();
            cprm.NomeProv = dr["cprm"].ToString();
            cprm.Contador = !string.IsNullOrEmpty(dr["contador"].ToString()) ? Convert.ToInt32(dr["contador"]) : 0;
            cprm.FirmPcs = dr["firmPcs"].ToString(); 
            cprm.Codprov = !string.IsNullOrEmpty(dr["codprov"].ToString()) ? Convert.ToInt32(dr["codprov"]) : 0;
            return cprm;
        }

        private List<DashBoardDto> GetDayDateList(DataTable table)
        {
            var dashBoardList = new List<DashBoardDto>();
            foreach (var dr in table.AsEnumerable())
            {
                var dashBoard = new DashBoardDto();
                dashBoard.DiaSemana = dr["diaSemana"].ToString();
                dashBoard.DataSemana = dr["dataSemana"].ToString();
                dashBoard.Contador = !string.IsNullOrEmpty(dr["contador"].ToString()) ? Convert.ToInt32(dr["contador"].ToString()) : 0;
                dashBoardList.Add(dashBoard);
            }
            return dashBoardList;
        }

        private async Task<int> GetMaceboSituacao(string login, string dataSemana)
        {
            var data = $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{dataSemana:yyyy/MM/dd}')";
            var qry = $"select count(*) as total from mancebo where situacao='Pronto a Classificar' and lTrim(rTrim(qcriou))='{login.Trim()}' {data}";
            var firmDt = await _manceboRepository.GetDataTable(qry);
            var result = !string.IsNullOrEmpty(firmDt.Rows[0]["total"].ToString()) ? Convert.ToInt32(firmDt.Rows[0]["total"].ToString()) : 0;
            return result;
        }

        private DataTable GetDayDate()
        {
            var currentDate = DateTime.Today;
            var sunday = currentDate.AddDays((int)DayOfWeek.Sunday - (int)currentDate.DayOfWeek);

            var table = new DataTable();
            table.Clear();
            table.Columns.Add("diaSemana", typeof(string));
            table.Columns.Add("dataSemana", typeof(string));
            table.Rows.Clear();
            table.Rows.Add("Segunda-feira", sunday.AddDays(1).ToString("yyyy/MM/dd"));
            table.Rows.Add("Terça-feira", sunday.AddDays(2).ToString("yyyy/MM/dd"));
            table.Rows.Add("Quarta-feira", sunday.AddDays(3).ToString("yyyy/MM/dd"));
            table.Rows.Add("Quinta-feira", sunday.AddDays(4).ToString("yyyy/MM/dd"));
            table.Rows.Add("Sexta-feira", sunday.AddDays(5).ToString("yyyy/MM/dd"));
            return table;
        }
    }
}

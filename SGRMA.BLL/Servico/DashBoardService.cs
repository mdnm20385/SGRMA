using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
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
                var dashBoardList = new List <DashBoardDto>();

                var table = new DataTable();
                table.Clear();
                table.Columns.Add("diaSemana", typeof(string));
                table.Columns.Add("dataSemana", typeof(string));
                table.Columns.Add("contador", typeof(string));
                table.Rows.Clear();

                var dayDateDt=GetDayDate();
                foreach (var dr in dayDateDt.AsEnumerable())
                {
                    var contador = await GetMaceboSituacao(login,dr["dataSemana"].ToString());
                    table.Rows.Add(dr["diaSemana"].ToString(), dr["dataSemana"].ToString(),contador);
                }

                dashBoardList = GetDayDateList(table);


                return dashBoardList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<DashBoardDto> GetSituacaoManceboAdmins()
        {
            try
            {
                var qryTotalFirm = $"select count(*) as total from mancebo where situacao='Pronto a Classificar'";
                var qryTotalProntoIncorp = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Pronto a Incorporar'";
                var qryTotalAc = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Aguarda Classificação'";
                var qryInapto = $"select count(*) as total from mancebo m join pics p on m.mancchave=p.mancchave where situacao='Inapto'";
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

        public async Task<List<DashBoardDto>> GetMapaSituacaoManceboAdmins()
        {
            try
            {
                var qry = $"select cprm,count(*) as contador from mancebo  where situacao='Pronto a Classificar' and cprm<>'' group by cprm";
                var responseDt = await _manceboRepository.GetDataTable(qry);
                var provList = GetCprmList(responseDt);
                return provList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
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
            cprm.NomeProv = dr[0].ToString();
            if (!string.IsNullOrEmpty(dr[1].ToString()))
            {
                cprm.Contador = Convert.ToInt32(dr[1]);
            }
            else
            {
                cprm.Contador = 0;
            }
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
           var data= $" and convert(datetime, convert(varchar(10), qcdatahora, 102)) = convert(datetime,'{dataSemana:yyyy/MM/dd}')";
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

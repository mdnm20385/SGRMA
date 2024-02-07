using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using SGRMA.BLL.GetObject;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.Api.Reports.DevReport.ConvocacaoPCS
{
    public class ManceboPcsList
    {
        private SqlConnection _sqlCon;
        public ManceboPcsList()
        {
            _sqlCon = new SqlConnection(GetConnection.GetConnectionString());
        }


        public List<ManceboPcs> GetData(string qry,string origem)
        {
            List<ManceboPcs> manceboList = new List<ManceboPcs>();
            _sqlCon.Open();
            var datatable = new DataTable();
            if (origem== "ListaMancebosProntoClassificar".Trim())
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = GetManceboList(datatable);
            }
            else if (origem == "EditalPCSPorDistrito")
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = GetManceboList(datatable); 
            }
            else if (origem == "EditalPCSPorProvincia")
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = GetManceboListEditalPcsPorProvincia(datatable);

            }
            else if (origem == "ListaMancebosProntoIncorporar")
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = GetListaManceboProntoIncorporar(datatable);

            }else if (origem== "EditalIncorporacaoPorDistrito")
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = GetEditalIncorporacaoPorDistrito(datatable);
            }
            else if (origem == "EditalIncorporacaoPorProvincia")
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = GetEditalIncorporacaoPorDistrito(datatable);
            }
            else if(origem== "EstatisticaIncorporacaoPorEspecial")
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = GetEstatisticaIncorporacaoPorEspecialList(datatable);
            }
            else if (origem == "ListaMancebosInaptos")
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = GetManceboInaptoList(datatable);
            }else if (origem == "ControlarUtilizadorLista")
            {
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = ControlarUtilizador(datatable);
            }
            else if (origem == "ControlarUtilizador")
            {
                var observasao = string.Empty;
                if (!qry.Contains("join"))
                {
                    observasao = "Inserir FIRM".Trim();
                }
                else if (qry.Contains("join"))
                {
                    observasao = "Inserir PCS".Trim();
                }
                var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                datatable = GetConnection.GetReturnTable(sqlComando);
                _sqlCon.Close();
                manceboList = UserControlar(datatable, observasao);
            }

            return manceboList;
        }

        


        //public List<ManceboPcs> GetDataEditalPcsPorProv(string qry, string origem)
        //{
        //    List<ManceboPcs> manceboList = new List<ManceboPcs>();
        //    _sqlCon.Open();
        //    var datatable = new DataTable();
        //    var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
        //    datatable = GetConnection.GetReturnTable(sqlComando);
        //    _sqlCon.Close();
        //    manceboList = GetManceboListEditalPcsPorProvincia(datatable);
        //    return manceboList;
        //}



        public void GravarReport(string edital,byte [] reportValue, int contador,string condicao, string reportName, string prov, string dist, string pad, string delegado, string sexoDelegado, string sexoMancebo,string dataApresInicio, string dataApresFim, string dataIncorpInicio, string dataIncorpFim,string turno)
        {
            var qry = "insert into Relatorio (relatorioStamp,edital,reportValue,contador,imprimir,condicao,reportName,prov,dist,pad,delegado,sexoDelegado,sexoMancebo,dataApresInicio,dataApresFim,dataIncorpInicio,dataIncorpFim,turno,dataActual) values(@relatorioStamp,@edital,@reportValue,@contador,@imprimir,@condicao,@reportName,@prov,@dist,@pad,@delegado,@sexoDelegado,@sexoMancebo,@dataApresInicio,@dataApresFim,@dataIncorpInicio,@dataIncorpFim,@turno,@dataActual)";
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
            sqlComando.Parameters.Add("@relatorioStamp", SqlDbType.VarChar).Value = Pbl.Stamp();
            sqlComando.Parameters.Add("@edital", SqlDbType.VarChar).Value = edital.Trim();
            sqlComando.Parameters.Add("@reportValue", SqlDbType.VarBinary).Value = reportValue; 
            sqlComando.Parameters.Add("@contador", SqlDbType.Int).Value = contador;
            sqlComando.Parameters.Add("@imprimir", SqlDbType.Bit).Value = false;
            sqlComando.Parameters.Add("@condicao", SqlDbType.VarChar).Value = condicao;
            sqlComando.Parameters.Add("@reportName", SqlDbType.VarChar).Value = reportName;
            sqlComando.Parameters.Add("@prov", SqlDbType.VarChar).Value = prov;
            sqlComando.Parameters.Add("@dist", SqlDbType.VarChar).Value = dist;
            sqlComando.Parameters.Add("@pad", SqlDbType.VarChar).Value = pad;
            sqlComando.Parameters.Add("@delegado", SqlDbType.VarChar).Value = delegado;
            sqlComando.Parameters.Add("@sexoDelegado", SqlDbType.VarChar).Value = sexoDelegado;
            sqlComando.Parameters.Add("@sexoMancebo", SqlDbType.VarChar).Value = sexoMancebo;
            sqlComando.Parameters.Add("@dataApresInicio", SqlDbType.VarChar).Value = dataApresInicio;
            sqlComando.Parameters.Add("@dataApresFim", SqlDbType.VarChar).Value = dataApresFim;
            sqlComando.Parameters.Add("@dataIncorpInicio", SqlDbType.VarChar).Value = dataIncorpInicio;
            sqlComando.Parameters.Add("@dataIncorpFim", SqlDbType.VarChar).Value = dataIncorpFim;
            sqlComando.Parameters.Add("@turno", SqlDbType.VarChar).Value = turno;
            sqlComando.Parameters.Add("@dataActual", SqlDbType.DateTime).Value = DateTime.Now;
            sqlComando.CommandType = CommandType.Text;
            sqlComando.ExecuteNonQuery();
            _sqlCon.Close();

        }
       
        public byte[] GetReport(int contador,string origem)
        {
            var qry = $"select * from Relatorio where contador={contador} and reportName='{origem!.Trim()}'";
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
            var returnDt = GetConnection.GetReturnTable(sqlComando);
            _sqlCon.Close();
            byte[] bytes=null;
            foreach (DataRow item in returnDt.Rows)
            {
                bytes = (byte[])item["reportValue"];
            }

            var syt = bytes.ToString();

            return bytes;
        }

        public RelatorioDto GetAllReport(int contador,string reportName, string dataApresInicio, string dataApresFim, string dataIncorpInicio, string dataIncorpFim,string turno)
        {
            var cond = string.Empty;
            if (!string.IsNullOrEmpty(dataApresInicio) && !string.IsNullOrEmpty(dataApresFim))
            {
                //cond+= $" and dataApresInicio='{dataApresInicio}' and dataApresFim='{dataApresFim}'";
                cond += $" and convert(datetime, convert(varchar(10), dataApresInicio, 102)) >= convert(datetime,'{dataApresInicio}') and convert(datetime, convert(varchar(10), dataApresFim, 102)) <= convert(datetime,'{dataApresFim}')";
            }
            else if (!string.IsNullOrEmpty(dataIncorpInicio) && !string.IsNullOrEmpty(dataIncorpFim))
            {
                //cond += $" and dataIncorpInicio='{dataIncorpInicio}' and dataIncorpFim='{dataIncorpFim}' and turno='{turno}'";
                cond += $" and convert(datetime, convert(varchar(10), dataIncorpInicio, 102)) >= convert(datetime,'{dataIncorpInicio}') and convert(datetime, convert(varchar(10), dataIncorpFim, 102)) <= convert(datetime,'{dataIncorpFim}')  and turno='{turno}'";
            }

            var qry = $"select * from Relatorio where contador={contador} and reportName='{reportName.Trim()}'"+cond;
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
            var returnDt = GetConnection.GetReturnTable(sqlComando);
            _sqlCon.Close();
            var condicao = string.Empty;
            var relatorio = new RelatorioDto();
            foreach (DataRow item in returnDt.Rows)
            {
                
                relatorio.RelatorioStamp = item["relatorioStamp"].ToString();
                relatorio.Edital = item["edital"].ToString();
                relatorio.ReportValue = (byte[])item["reportValue"];
                relatorio.Contador = Convert.ToInt32(item["contador"]);
                relatorio.Imprimir = Convert.ToBoolean(item["imprimir"]);
                relatorio.Condicao = item["condicao"].ToString();
                relatorio.ReportName = item["reportName"].ToString();
                relatorio.Prov = item["prov"].ToString();
                relatorio.Dist = item["dist"].ToString();
                relatorio.Pad = item["pad"].ToString();
                relatorio.Delegado = item["delegado"].ToString();
                relatorio.SexoDelegado = item["sexoDelegado"].ToString();
                relatorio.SexoMancebo = item["sexoMancebo"].ToString();
                relatorio.DataApresInicio = item["dataApresInicio"].ToString();
                relatorio.DataApresFim = item["dataApresFim"].ToString();
                relatorio.DataIncorpInicio = item["dataIncorpInicio"].ToString();
                relatorio.DataIncorpFim = item["dataIncorpFim"].ToString();
                relatorio.Turno = item["turno"].ToString();
                relatorio.DataActual = Convert.ToDateTime(item["dataActual"]);

            }
            
            return relatorio;
        }

        private List<ManceboPcs> GetManceboList(DataTable datatable)
        {
            var mancList = new List<ManceboPcs>();
            foreach (DataRow item in datatable.Rows)
            {
                var manc = new ManceboPcs();
                manc.Nim = Convert.ToInt64(item["nim"]);
                manc.Nome = item["nome"].ToString();
                manc.Datanasc = Convert.ToDateTime(item["datanasc"]);
                manc.Sexo = item["sexo"].ToString();
                manc.Cprm = item["cprm"].ToString();
                manc.Prprov = item["prprov"].ToString();
                manc.Prdist = item["prdist"].ToString();
                manc.Prpadm = item["prpadm"].ToString();
                manc.Prlocalid = item["prlocalid"].ToString();
                manc.Situacao = item["situacao"].ToString();
                mancList.Add(manc);
            }

            return mancList;
        }

        private List<ManceboPcs> GetEstatisticaIncorporacaoPorEspecialList(DataTable datatable)
        {
            var mancList = new List<ManceboPcs>();
            foreach (DataRow item in datatable.Rows)
            {
                var manc = new ManceboPcs();
                manc.Prprov = item["prprov"].ToString();
                manc.Prdist = item["prdist"].ToString();
                manc.Prpadm = item["prpadm"].ToString();
                manc.Prlocalid = item["prlocalid"].ToString();
                manc.Especialdad = item["especialdad"].ToString();
                manc.Masculinos = Convert.ToInt32(item["Masculinos"]);
                manc.Femininos = Convert.ToInt32(item["Femininos"]);
                mancList.Add(manc);
            }

            return mancList;
        }


        private List<ManceboPcs> GetManceboInaptoList(DataTable datatable)
        {
            var mancList = new List<ManceboPcs>();
            foreach (DataRow item in datatable.Rows)
            {
                var manc = new ManceboPcs();
                manc.Nim = Convert.ToInt64(item["nim"]);
                manc.Nome = item["nome"].ToString();
                manc.Datanasc = Convert.ToDateTime(item["datanasc"]);
                manc.Sexo = item["sexo"].ToString();
                manc.Cprm = item["cprm"].ToString();
                manc.Prprov = item["prprov"].ToString();
                manc.Prdist = item["prdist"].ToString();
                manc.Prpadm = item["prpadm"].ToString();
                manc.Prlocalid = item["prlocalid"].ToString();
                manc.Situacao = item["situacao"].ToString();
                mancList.Add(manc);
            }

            return mancList;
        }

        private List<ManceboPcs> ControlarUtilizador(DataTable datatable)
        {
            var mancList = new List<ManceboPcs>();
            foreach (DataRow dr in datatable.Rows)
            {
                var manc = new ManceboPcs();
                manc.Nim = Convert.ToInt64(dr["nim"]);
                manc.Nome = dr["nome"].ToString();
                manc.Bi = dr["bi"].ToString();
                manc.Talao = dr["talao"].ToString();
                mancList.Add(manc);
            }
            return mancList;
        }

        private List<ManceboPcs> UserControlar(DataTable datatable,string observasao)
        {
            var mancList = new List<ManceboPcs>();
            foreach (DataRow dr in datatable.Rows)
            {
                var manc = new ManceboPcs();
                manc.Obsevacao = observasao;
                manc.Contador = dr["contador"].ToString();
                manc.Data = Convert.ToDateTime(dr["data"]).ToString("dd/MM/yyyy");
                mancList.Add(manc);
            }
            return mancList;
        }

        private List<ManceboPcs> GetManceboListEditalPcsPorProvincia(DataTable datatable)
        {
            var mancList = new List<ManceboPcs>();
            foreach (DataRow item in datatable.Rows)
            {
                var manc = new ManceboPcs();
                manc.Nim = Convert.ToInt64(item["nim"]);
                manc.Nome = item["nome"].ToString();
                manc.Datanasc = Convert.ToDateTime(item["datanasc"]);
                manc.Datapres = Convert.ToDateTime(item["datapres"]);
                manc.Cprm = item["cprm"].ToString();
                manc.Centro = item["centro"].ToString();
                manc.Prpadm = item["prpadm"].ToString();
                manc.Situacao = item["situacao"].ToString();
                mancList.Add(manc);
            }

            return mancList;
        }

        private List<ManceboPcs> GetListaManceboProntoIncorporar(DataTable datatable)
        {
            var mancList = new List<ManceboPcs>();
            foreach (DataRow item in datatable.Rows)
            {
                var manc = new ManceboPcs();
                manc.Nim = Convert.ToInt64(item["nim"]);
                manc.Nome = item["nome"].ToString();
                manc.Datanasc = Convert.ToDateTime(item["datanasc"]);
                manc.Niveltec = item["niveltec"].ToString();
                manc.Sexo = item["sexo"].ToString();
                manc.Cprm = item["cprm"].ToString();
                manc.Prprov = item["prprov"].ToString();
                manc.Prdist = item["prdist"].ToString();
                manc.Prpadm = item["prpadm"].ToString();
                manc.Prlocalid = item["prlocalid"].ToString();
                manc.Situacao = item["situacao"].ToString();
                mancList.Add(manc);
            }

            return mancList;
        }

        private List<ManceboPcs> GetEditalIncorporacaoPorDistrito(DataTable datatable)
        {

            var mancList = new List<ManceboPcs>();
            foreach (DataRow item in datatable.Rows)
            {
                var manc = new ManceboPcs();
                manc.Nim = Convert.ToInt64(item["nim"]);
                manc.Nome = item["nome"].ToString();
                manc.Cprm = item["cprm"].ToString();
                //manc.Prprov = item["prprov"].ToString();
                //manc.Prdist = item["prdist"].ToString();
                manc.Prpadm = item["prpadm"].ToString();
                manc.Cibm = item["cibm"].ToString();
                manc.Destino = item["destino"].ToString();
                manc.Turno = item["turno"].ToString();
                manc.Mpadm = item["mpadm"].ToString();
                manc.Mlocalid = item["Mlocalid"].ToString();
                manc.Morquart = item["morquart"].ToString();
                manc.Morncasa = item["morncasa"].ToString();
                manc.Especialdad = item["especialdad"].ToString();
                manc.Situacao = item["situacao"].ToString();
                mancList.Add(manc);
            }

            return mancList;
        }

        public int GetSelectedReport(string edital, string reportName,string cprm, string dist, string pad, string delegado, string sexoDelegado, string sexoMancebo, DateTime dataInicio, DateTime dataFim,int contador,string turno)
        {
            int resultado = 0;
            var qry = string.Empty;
            if (reportName!.Trim()== "EditalPCSPorProvincia".Trim())
            {
                //qry = $"select * from Relatorio where edital='{edital!.Trim()}' and reportName='{reportName!.Trim()}' and prov='{cprm.Trim()}' and dist='{dist.Trim()}' and pad='{pad.Trim()}' and delegado='{delegado.Trim()}' and sexoDelegado='{sexoDelegado.Trim()}' and sexoMancebo='{sexoMancebo.Trim()}' and convert(datetime, convert(varchar(10), dataApresInicio, 102))=convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), dataApresFim, 102))=convert(datetime,'{dataFim:yyyy/MM/dd}')";
                qry = $"select * from Relatorio where edital='{edital!.Trim()}' and reportName='{reportName!.Trim()}' and prov='{cprm.Trim()}' and dist='{dist.Trim()}' and pad='{pad.Trim()}' and delegado='{delegado.Trim()}' and sexoDelegado='{sexoDelegado.Trim()}' and sexoMancebo='{sexoMancebo.Trim()}' and convert(datetime, convert(varchar(10), dataApresInicio, 102)) >= convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), dataApresFim, 102)) <= convert(datetime,'{dataFim:yyyy/MM/dd}')";
            }
            else if (reportName!.Trim() == "EditalIncorporacaoPorProvincia".Trim())
            {
                //qry = $"select * from Relatorio where edital='{edital!.Trim()}' and reportName='{reportName!.Trim()}' and prov='{cprm.Trim()}' and dist='{dist.Trim()}' and pad='{pad.Trim()}' and delegado='{delegado.Trim()}' and sexoDelegado='{sexoDelegado.Trim()}' and sexoMancebo='{sexoMancebo.Trim()}' and convert(datetime, convert(varchar(10), dataIncorpInicio, 102))=convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), dataIncorpFim, 102))=convert(datetime,'{dataFim:yyyy/MM/dd}') and turno='{turno!.Trim()}'";
                qry = $"select * from Relatorio where edital='{edital!.Trim()}' and reportName='{reportName!.Trim()}' and prov='{cprm.Trim()}' and dist='{dist.Trim()}' and pad='{pad.Trim()}' and delegado='{delegado.Trim()}' and sexoDelegado='{sexoDelegado.Trim()}' and sexoMancebo='{sexoMancebo.Trim()}' and convert(datetime, convert(varchar(10), dataIncorpInicio, 102)) >= convert(datetime,'{dataInicio:yyyy/MM/dd}') and convert(datetime, convert(varchar(10), dataIncorpFim, 102)) <= convert(datetime,'{dataFim:yyyy/MM/dd}') and turno='{turno!.Trim()}'";

                
            }
            
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
            var returnDt = GetConnection.GetReturnTable(sqlComando);
            _sqlCon.Close();

            resultado = returnDt.Rows.Count==0 ? 0 : 1;
            return resultado;
        }

        public void EditEditalPcsPorProvincia(int i,string reportName)
        {
            var qry = $"update Relatorio set imprimir=1 where contador={i} and reportName='{reportName!.Trim()}'";
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
            sqlComando.CommandType = CommandType.Text;
            sqlComando.ExecuteNonQuery();
            _sqlCon.Close();
        }

        public UsuarDto GetDetalheDelegado(string utilizadorSist)
        {
            UsuarDto usuar = new UsuarDto();
            var utilizadorCprm = $"select * from usuar where login='{utilizadorSist.Trim()}'";
            _sqlCon.Open();
            var sqlComando = new SqlCommand(utilizadorCprm.Trim(), _sqlCon);
            var datatable = GetConnection.GetReturnTable(sqlComando);
            _sqlCon.Close();
            var cprm = datatable.Rows[0]["cprm"].ToString();

            var qry = $"select * from usuar where cprm = '{cprm.Trim()}' and selectDelegado = 1 and usaadmin = 0 and estaactivo = 0";
            _sqlCon.Open();
            var sqlComando2 = new SqlCommand(qry.Trim(), _sqlCon);
            var delegadoDetalheDt = GetConnection.GetReturnTable(sqlComando2);
            _sqlCon.Close();
            usuar = GetDelegadoDetalhe(delegadoDetalheDt);
            return usuar;
        }

        private UsuarDto GetDelegadoDetalhe(DataTable dataTable)
        {
            var usuarDto = new UsuarDto();
            usuarDto.Sexo = dataTable.Rows[0].Field<string>("sexo");
            usuarDto.NivelAcademico = dataTable.Rows[0].Field<string>("nivelAcademico");
            usuarDto.SelMilitar = dataTable.Rows[0].Field<bool>("selMilitar");
            usuarDto.Patente = dataTable.Rows[0].Field<string>("patente");
            usuarDto.Username = dataTable.Rows[0].Field<string>("username");
            usuarDto.Cprm = dataTable.Rows[0].Field<string>("cprm");
            return usuarDto;
        }

        public string GetLocalizacaoCprm(string cprm)
        {
            
            var localiza = $"select nr_rua_avenida,localizacao,telefone,telefax from cprm where descricao='{cprm.Trim()}'";
            _sqlCon.Open();
            var sqlComando = new SqlCommand(localiza.Trim(), _sqlCon);
            var dataTable = GetConnection.GetReturnTable(sqlComando);
            _sqlCon.Close();
            var _localizaCprm = LocalizacaoCprm(dataTable, cprm);
            return _localizaCprm;
        }

        private string LocalizacaoCprm(DataTable dataTable, string cprm)
        {
            var cprmDto = new CprmDto();
            var _localizaCprm = string.Empty;
            //cprmDto.Codcprm = dataTable.Rows[0].Field<decimal>("codcprm");
            //cprmDto.Provchave = dataTable.Rows[0].Field<string>("provchave");
            //cprmDto.Descricao = dataTable.Rows[0].Field<string>("descricao");
            cprmDto.Localizacao = dataTable.Rows[0].Field<string>("localizacao");
            cprmDto.Telefax = dataTable.Rows[0].Field<string>("telefax");
            //cprmDto.Email = dataTable.Rows[0].Field<string>("email");
            cprmDto.Telefone = dataTable.Rows[0].Field<string>("telefone");
            cprmDto.NrRuaAvenida = dataTable.Rows[0].Field<string>("nr_rua_avenida");
            //cprmDto.Qcriou = dataTable.Rows[0].Field<string>("qcriou");
            //cprmDto.Qcdatahora = dataTable.Rows[0].Field<DateTime>("Qcdatahora");
            //cprmDto.Qalterou = dataTable.Rows[0].Field<string>("qalterou");
            //cprmDto.Qadatahora = dataTable.Rows[0].Field<DateTime>("qadatahora");


            if (!string.IsNullOrEmpty(cprmDto.Telefone))
            {
                if (!string.IsNullOrEmpty(cprmDto.NrRuaAvenida))
                {
                    _localizaCprm = cprmDto.Localizacao + " - Nº " + cprmDto.NrRuaAvenida + " - Telefone nº " + cprmDto.Telefone + " - Fax nº " + cprmDto.Telefax + " - " + cprm!.Trim() + " - Moçambique";
                }
                else
                {
                    _localizaCprm = cprmDto.Localizacao + " - Telefone nº " + cprmDto.Telefone + " - Fax nº " + cprmDto.Telefax + " - " + cprm!.Trim() + " - Moçambique";
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(cprmDto.NrRuaAvenida))
                {
                    _localizaCprm = cprmDto.Localizacao + " - Nº " + cprmDto.NrRuaAvenida + " - Fax nº " + cprmDto.Telefax + " - " + cprm!.Trim() + " - Moçambique";
                }
                else
                {
                    _localizaCprm = cprmDto.Localizacao + " - Fax nº " + cprmDto.Telefax + " - " + cprm!.Trim() + " - Moçambique";
                }
            }
            return _localizaCprm;
        }

        public string GetNumeroDeclaracao(string cprmDec)
        {
            var qry = $"select count(*) as total from Declaracao where cprm='{cprmDec.Trim()}'";
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
            var dataTable = GetConnection.GetReturnTable(sqlComando);
            _sqlCon.Close();
            var num = dataTable.Rows[0]["total"].ToString();
            return num;
        }

        public string GetManceboChave(long nim)
        {
            var qry = $"select mancchave from mancebo where nim={nim}";
            _sqlCon.Open();
            var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
            var dataTable = GetConnection.GetReturnTable(sqlComando);
            _sqlCon.Close();
            var mancchave = dataTable.Rows[0]["mancchave"].ToString();
            return mancchave;
        }

        public void DeclaracaoEmissao(int declaracaoNo, string numeroDeclaracao, decimal codDeclaracaoSobReg, string nrDeclaracaoProvincial, int tipo, string destino, string descDeclaracao, string cprmOrigem, string localchave,string login, int actualSistemaOrigem)
        {
            

            try
            {
                var dec = new Model.Declaracao();
                var stamp = Pbl.Stamp();

                if (actualSistemaOrigem != 3)
                {

                    dec.DeclaracaoStamp = stamp;
                    dec.CodDeclaracao = declaracaoNo;
                    dec.DeclaracaoNo = numeroDeclaracao;
                    dec.TipoDeclaracao = tipo;
                    dec.Destinatario = destino;
                    dec.DescricaoDeclaracao = descDeclaracao;
                    dec.Qcriou = login;
                    dec.Qcdatahora = DateTime.Now;
                    var qcdatahora = dec.Qcdatahora.Day + "/" + dec.Qcdatahora.Month + "/" + dec.Qcdatahora.Year;
                    dec.Qalterou = login;
                    dec.Qadatahora = DateTime.Now;
                    var qadatahora = dec.Qadatahora.Day + "/" + dec.Qadatahora.Month + "/" + dec.Qadatahora.Year;
                    dec.Mancchave = localchave;
                    dec.CodDeclaracaoSobRegisto = codDeclaracaoSobReg;
                    dec.NrDeclaracaoProvincial = nrDeclaracaoProvincial;
                    dec.CprmOrigem = cprmOrigem;
                    dec.ActualSistemaOrigem = Convert.ToBoolean(actualSistemaOrigem);
                    dec.CprmImpressao = cprmOrigem;
                    var qry = $"insert into Declaracao values ({dec.CodDeclaracao},'{dec.DeclaracaoStamp}','{dec.DeclaracaoNo}',{dec.TipoDeclaracao},'{dec.Destinatario}','{dec.DescricaoDeclaracao}','{dec.CprmImpressao}','{dec.Qcriou.Trim()}',Convert(datetime,'{qcdatahora}',103),'{dec.Qalterou}',Convert(datetime,'{qadatahora}',103),'{dec.Mancchave.Trim()}',{dec.CodDeclaracaoSobRegisto},'{dec.NrDeclaracaoProvincial}','{dec.CprmOrigem}',{actualSistemaOrigem},'{dec.CprmImpressao}')";
                    _sqlCon.Open();
                    var sqlComando = new SqlCommand(qry.Trim(), _sqlCon);
                    sqlComando.CommandType = CommandType.Text;
                    sqlComando.ExecuteNonQuery();
                    //var result = GeralCallService.InsertOrUpdate(qry);
                    _sqlCon.Close();
                }
                else if (actualSistemaOrigem == 3)
                {
                    var qryTotal = $"select count(*) as total from DeclaracaoNaoRegularizada where cprm='{cprmOrigem.Trim()}''";
                    _sqlCon.Open();
                    var sqlComando = new SqlCommand(qryTotal.Trim(), _sqlCon);
                    var numero = GetConnection.GetReturnTable(sqlComando).Rows[0]["total"].ToString();
                    _sqlCon.Close();

                    var declara = new DeclaracaoNaoRegularizada();
                    declara.CodDeclaracao = declaracaoNo;
                    declara.DeclaracaonaoregStamp = stamp;
                    //declara.Nome = txtNrecNome.Text.Trim();
                    //declara.Pai = txtNrecPai.Text.Trim();
                    //declara.Mae = txtNrecMae.Text.Trim();
                    //declara.Datanasc = dtDataNasc.Value;
                    //declara.Situacao = cbxNrecSituacao.Text.Trim();
                    declara.DeclaracaoNo = numeroDeclaracao;
                    declara.DeclaracaoNaoReg = numero;
                    declara.TipoDeclaracao = tipo;
                    declara.Destinatario = destino;
                    declara.DescricaoDeclaracao = descDeclaracao;
                    declara.Cprm = cprmOrigem;
                    //declara.Qcriou = Pbl.Login;
                    declara.Qcdatahora = DateTime.Now;
                    declara.Qalterou = "";
                    declara.Qadatahora = Pbl.SqlDate;
                    var datanasc = declara.Datanasc.Day + "/" + declara.Datanasc.Month + "/" + declara.Datanasc.Year;

                    //var qry2 = $"insert into DeclaracaoNaoRegularizada values ({declara.CodDeclaracao},'{declara.DeclaracaonaoregStamp}','{declara.Nome}','{declara.Pai}','{declara.Mae}',Convert(datetime,'{datanasc}',103),'{declara.Situacao}','{declara.DeclaracaoNo}','{declara.DeclaracaoNaoReg}',{declara.TipoDeclaracao},'{declara.Destinatario}','{declara.DescricaoDeclaracao}','{declara.Cprm}','{declara.Qcriou}',Convert(datetime,'{declara.Qcdatahora}',103),'{declara.Qalterou}',Convert(datetime,'{declara.Qadatahora}',103))";
                    //var result = GeralCallService.InsertOrUpdate(qry2);

                    //dec.DeclaracaoStamp = stamp;
                    //dec.CodDeclaracao = declaracaoNo;
                    //dec.DeclaracaoNo = numeroDeclaracao;
                    //dec.TipoDeclaracao = tipo;
                    //dec.Destinatario = destino;
                    //dec.DescricaoDeclaracao = descDeclaracao;
                    //dec.Qcriou = Pbl.Login;
                    //dec.Qcdatahora = Pbl.SqlDate;
                    //var qcdatahora = dec.Qcdatahora.Day + "/" + dec.Qcdatahora.Month + "/" + dec.Qcdatahora.Year;
                    //dec.Qalterou = Pbl.Login;
                    //dec.Qadatahora = Pbl.SqlDate;
                    //var qadatahora = dec.Qadatahora.Day + "/" + dec.Qadatahora.Month + "/" + dec.Qadatahora.Year;
                    //dec.Mancchave = LocalChave;
                    //dec.CodDeclaracaoSobRegisto = codDeclaracaoSobReg;
                    //dec.NrDeclaracaoProvincial = nrDeclaracaoProvincial;
                    //dec.CprmOrigem = cprmOrigem;
                    //dec.ActualSistemaOrigem = Convert.ToBoolean(actualSistemaOrigem);
                    //dec.CprmImpressao = Pbl.UtilizadorSistemaCprm;
                    //var qry = $"insert into Declaracao values ({dec.CodDeclaracao},'{dec.DeclaracaoStamp}','{dec.DeclaracaoNo}',{dec.TipoDeclaracao},'{dec.Destinatario}','{dec.DescricaoDeclaracao}','{dec.CprmImpressao}','{dec.Qcriou}',Convert(datetime,'{qcdatahora}',103),'{dec.Qalterou}',Convert(datetime,'{qadatahora}',103),'{dec.Mancchave}',{dec.CodDeclaracaoSobRegisto},'{dec.NrDeclaracaoProvincial}','{dec.CprmOrigem}',{actualSistemaOrigem},'{dec.CprmImpressao}')";
                    //var result2 = GeralCallService.InsertOrUpdate(qry);
                }
                else
                {

                }

            }
            catch
            {
                // ignored
            }

            
            
        }

        
    }

}
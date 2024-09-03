using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DevExpress.Office.Utils;
using DevExpress.XtraCharts.Native;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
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
                var dataManc = qry.Trim();
                var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                manceboList = mancList;
            }
            else if (origem == "EditalPCSPorDistrito")
            {
                var dataManc = qry.Trim();
                var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                manceboList = mancList;
            }
            else if (origem == "EditalPCSPorProvincia")
            {
                var dataManc = qry.Trim();
                var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                manceboList = mancList;

            }
            else if (origem == "ListaMancebosProntoIncorporar")
            {
                var dataManc = qry.Trim();
                var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                manceboList = mancList;
            }
            else if (origem== "EditalIncorporacaoPorDistrito")
            {
                var dataManc = qry.Trim();
                var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                manceboList = mancList;
            }
            else if (origem == "EditalIncorporacaoPorProvincia")
            {
                var dataManc = qry.Trim();
                var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                manceboList = mancList;
            }
            else if(origem== "EstatisticaIncorporacaoPorEspecial")
            {
                var dataManc = qry.Trim();
                var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                manceboList = mancList;
            }
            else if (origem == "ListaMancebosInaptos")
            {
                var dataManc = qry.Trim();
                var mancList = JsonConvert.DeserializeObject<List<ManceboPcs>>(dataManc);
                manceboList = mancList;
            }
            else if (origem == "ControlarUtilizadorLista")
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
            else if (origem == "MapaEstatistico")
            {
                var listaProv = qry.Trim();
                var listProv = JsonConvert.DeserializeObject<List<ManceboPcs>>(listaProv);
                manceboList = listProv;
            }
            else if (origem== "MapaEstatisticoGeralCPRM")
            {
                var listaProv = qry.Trim(); 
                var listProv = JsonConvert.DeserializeObject<List<ManceboPcs>>(listaProv);
                manceboList = listProv;
            }else if (origem == "Desmobilizado")
            {
                var listaManc = qry.Trim();
                var manc = JsonConvert.DeserializeObject<List<Mancebo>>(listaManc);
                var listaMancs = GetMancList(manc);
                manceboList = listaMancs;
            }

            return manceboList;
        }

        private List<ManceboPcs> GetMancList(List<Mancebo> mancList)
        {
            var manceboPcsList=new List<ManceboPcs>();
            foreach (var mancebo in mancList.AsEnumerable())
            {
                var manc = GetManc(mancebo);
                manceboPcsList.Add(manc);
            }
            return manceboPcsList;
        }

        private ManceboPcs GetManc(Mancebo mancebo)
        {
            var manc = new ManceboPcs();
            manc.Nim = mancebo.Nim;
            manc.Nome = mancebo.Nome;
            manc.Sexo = mancebo.Sexo;
            manc.Cprm = mancebo.Cprm;
            manc.Prprov = mancebo.Prprov;
            manc.Prdist = mancebo.Prdist;
            manc.Prpadm = mancebo.Prpadm;
            manc.Prlocalid = mancebo.Prlocalid;
            manc.Situacao = mancebo.Situacao;
            manc.OrgaoDescricao = mancebo.OrgaoDescricao;
            manc.UnidadeDescricao = mancebo.UnidadeDescricao;
            manc.OrdemServico = mancebo.OrdemServico;
            return manc;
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
            cprmDto.Localizacao = dataTable.Rows[0].Field<string>("localizacao");
            cprmDto.Telefax = dataTable.Rows[0].Field<string>("telefax");
            cprmDto.Telefone = dataTable.Rows[0].Field<string>("telefone");
            cprmDto.NrRuaAvenida = dataTable.Rows[0].Field<string>("nr_rua_avenida");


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

        public void DeclaracaoEmissao(int declaracaoNo, string numeroDeclaracao, decimal codDeclaracaoSobReg, string nrDeclaracaoProvincial, int tipo, string destino, string descDeclaracao, string cprmOrigem,string nome,string pai,string mae,string dataNasc,string situacao, string localchave,string login, int actualSistemaOrigem)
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
                    _sqlCon.Close();
                }
                else if (actualSistemaOrigem == 3)
                {
                    var qryTotal = $"select count(*) as total from DeclaracaoNaoRegularizada where cprm='{cprmOrigem.Trim()}'";
                    _sqlCon.Open();
                    var sqlComando = new SqlCommand(qryTotal.Trim(), _sqlCon);
                    var numero = GetConnection.GetReturnTable(sqlComando).Rows[0]["total"].ToString();
                    _sqlCon.Close();

                    var declara = new DeclaracaoNaoRegularizada();
                    declara.CodDeclaracao = declaracaoNo;
                    declara.DeclaracaonaoregStamp = stamp;
                    //nome,pai,mae,dataNasc,situacao,
                    declara.Nome = nome;
                    declara.Pai = pai;
                    declara.Mae = mae;
                    if (!string.IsNullOrEmpty(dataNasc))
                    {
                        declara.Datanasc = Convert.ToDateTime(dataNasc);
                    }
                    declara.Situacao = situacao;
                    declara.DeclaracaoNo = numeroDeclaracao;
                    declara.DeclaracaoNaoReg = numero;
                    declara.TipoDeclaracao = tipo;
                    declara.Destinatario = destino;
                    declara.DescricaoDeclaracao = descDeclaracao;
                    declara.Cprm = cprmOrigem;
                    declara.Qcriou = login;
                    declara.Qcdatahora = DateTime.Now;
                    declara.Qalterou = "";
                    declara.Qadatahora = DateTime.Now;
                    var datanasc = $"{declara.Datanasc:dd/MM/yyyy}";
                    var qry2 = $"insert into DeclaracaoNaoRegularizada values ({declara.CodDeclaracao},'{declara.DeclaracaonaoregStamp}','{declara.Nome}','{declara.Pai}','{declara.Mae}',Convert(datetime,'{datanasc}',103),'{declara.Situacao}','{declara.DeclaracaoNo}','{declara.DeclaracaoNaoReg}',{declara.TipoDeclaracao},'{declara.Destinatario}','{declara.DescricaoDeclaracao}','{declara.Cprm}','{declara.Qcriou}',Convert(datetime,'{declara.Qcdatahora}',103),'{declara.Qalterou}',Convert(datetime,'{declara.Qadatahora}',103))";
                    _sqlCon.Open();
                    var sqlComando2 = new SqlCommand(qry2.Trim(), _sqlCon);
                    sqlComando2.CommandType = CommandType.Text;
                    sqlComando2.ExecuteNonQuery();
                    _sqlCon.Close();

                    dec.DeclaracaoStamp = stamp;
                    dec.CodDeclaracao = declaracaoNo;
                    dec.DeclaracaoNo = numeroDeclaracao;
                    dec.TipoDeclaracao = tipo;
                    dec.Destinatario = destino;
                    dec.DescricaoDeclaracao = descDeclaracao;
                    dec.Qcriou = Pbl.Login;
                    dec.Qcdatahora = DateTime.Now;
                    var qcdatahora = $"{declara.Qcdatahora:dd/MM/yyyy}"; 
                    dec.Qalterou = Pbl.Login;
                    dec.Qadatahora = DateTime.Now;
                    var qadatahora = $"{declara.Qadatahora:dd/MM/yyyy}";
                    dec.Mancchave = localchave;
                    dec.CodDeclaracaoSobRegisto = codDeclaracaoSobReg;
                    dec.NrDeclaracaoProvincial = nrDeclaracaoProvincial;
                    dec.CprmOrigem = cprmOrigem;
                    dec.ActualSistemaOrigem = Convert.ToBoolean(actualSistemaOrigem);
                    dec.CprmImpressao = cprmOrigem;
                    var qry3 = $"insert into Declaracao values ({dec.CodDeclaracao},'{dec.DeclaracaoStamp}','{dec.DeclaracaoNo}',{dec.TipoDeclaracao},'{dec.Destinatario}','{dec.DescricaoDeclaracao}','{dec.CprmImpressao}','{dec.Qcriou}',Convert(datetime,'{qcdatahora}',103),'{dec.Qalterou}',Convert(datetime,'{qadatahora}',103),'{dec.Mancchave}',{dec.CodDeclaracaoSobRegisto},'{dec.NrDeclaracaoProvincial}','{dec.CprmOrigem}',{actualSistemaOrigem},'{dec.CprmImpressao}')";
                    _sqlCon.Open();
                    var sqlComando3 = new SqlCommand(qry3.Trim(), _sqlCon);
                    sqlComando3.CommandType = CommandType.Text;
                    sqlComando3.ExecuteNonQuery();
                    _sqlCon.Close();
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
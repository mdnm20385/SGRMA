using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SGRMA.BLL.GetObject.Key;
using SGRMA.BLL.GetObject.Rsa;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.ConexaoAntigoSistema;
using SGRMA.DAL.Repository;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class AntigoSistemaService : IAntigoSistemaService
    {
        private readonly IGenericRepository<Cadastro> _cadastroRepository;
        private readonly IUsuarService _usuarService;

        public AntigoSistemaService(IGenericRepository<Cadastro> cadastroRepository, IUsuarService usuarService)
        {
            _cadastroRepository = cadastroRepository;
            _usuarService = usuarService;
        }


        public async Task<List<CadastroDto>> GetDataAntigoSistema(string nimnome, string login, string bd)
        {

            try
            {
                var senha = GetSenha(login);
                bd = GetBd(bd);

                AntigoSistema.CriarLogin(login, senha, bd, _cadastroRepository);
                string qry;

                if (Regex.IsMatch(nimnome, @"^\d+$"))
                {
                    qry = bd == @"Inhambane".Trim() ? $"select * from CADASTRO where Anorecenseamento={nimnome}" : $"select * from CADASTRO where Nim={nimnome}";
                }
                else
                {
                    var nomequote = await _cadastroRepository.CheckSingleQuote(nimnome);
                    qry = $"select * from CADASTRO where lower(lTrim(rTrim(Nome))) like '%{nomequote.ToLower().Trim()}%'";
                }

                var resultDt = await _cadastroRepository.GetDataAntigoSistema(qry, AntigoSistema.ConnectionString(login, senha, bd));


                if (resultDt.Rows.Count > 0)
                {
                    var listCadastro = GetDataCadastros(resultDt);
                    return listCadastro;
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                throw new TaskCanceledException("Erro");
            }

        }

        public async Task<CadastroSituacaoDto> GetCadastroAntigoSistemas(string nim, string nome, string bd, string login)
        {
            try
            {
                var senha = GetSenha(login);
                bd = GetBd(bd);

                AntigoSistema.CriarLogin(login, senha, bd, _cadastroRepository);
                string qry;

                qry = $"select * from CADASTRO where lower(lTrim(rTrim(Nome)))='{nome!.ToLower().Trim()}' and nim={nim}";
                var resultDt = await _cadastroRepository.GetDataAntigoSistema(qry, AntigoSistema.ConnectionString(login, senha, bd));
                if (resultDt.Rows.Count > 0)
                {
                    var listCadastro = await Situacao(GetDataCadastros(resultDt)[0],login,senha,bd, resultDt);
                    return listCadastro;
                }
                else
                {
                    return null;
                }

            }
            catch(Exception ex)
            {
                throw new TaskCanceledException("Erro: "+ ex.Message);
            }
        }

        private async Task<CadastroSituacaoDto> Situacao(CadastroDto cadastroDto,string login,string senha,string bd,DataTable resultDt)
        {
            #region Situacao

            var cadastroSituacaoDto = new CadastroSituacaoDto();
            if (cadastroDto == null)
            {
                return null;
            }

            var qry1 = $"select Descricao from SITREC where Codigo = {cadastroDto.SituacaoRec}";
            var qry2 = $"select Descricao from SITCLAS where Codigo = {cadastroDto.SituacaoClass}";
            var qry3 = $"select Descricao from SITDISTR where Codigo = {cadastroDto.SituacaoDist}";
            var qry4 = $"select Descricao from SITRT where Codigo = {cadastroDto.SituacaoRt}";
            var sit1 = await _cadastroRepository.GetDataAntigoSistema(qry1, AntigoSistema.ConnectionString(login, senha, bd));
            var sit2 = await _cadastroRepository.GetDataAntigoSistema(qry2, AntigoSistema.ConnectionString(login, senha, bd));
            var sit3 = await _cadastroRepository.GetDataAntigoSistema(qry3, AntigoSistema.ConnectionString(login, senha, bd));
            var sit4 = await _cadastroRepository.GetDataAntigoSistema(qry4, AntigoSistema.ConnectionString(login, senha, bd));

            cadastroSituacaoDto.Nim = cadastroDto.Nim.ToString();
            cadastroSituacaoDto.Nome = cadastroDto.Nome;

            if (sit1.Rows.Count > 0)
            {
                cadastroSituacaoDto.SituacaoRec = sit1.Rows[0]["Descricao"].ToString()!.ToUpper();
                cadastroSituacaoDto.DataSituacaoRec = Convert.ToDateTime(resultDt.Rows[0]["Datasituacao_Rec"]);
            }
            else
            {
                cadastroSituacaoDto.SituacaoRec = "";
                //cadastroSituacaoDto.DataSituacaoRec = null;
            }

            if (sit2.Rows.Count > 0)
            {
                cadastroSituacaoDto.SituacaoClass = sit2.Rows[0]["Descricao"].ToString()!.ToUpper();
                cadastroSituacaoDto.DatasituacaoClass = Convert.ToDateTime(resultDt.Rows[0]["Datasituacao_Class"]);
            }
            else
            {
                cadastroSituacaoDto.SituacaoClass = "";
                //cadastroSituacaoDto.DatasituacaoClass = "";
            }

            if (sit3.Rows.Count > 0)
            {
                cadastroSituacaoDto.SituacaoDist = sit3.Rows[0]["Descricao"].ToString()!.ToUpper();
                cadastroSituacaoDto.DatasituacaoDist = Convert.ToDateTime(resultDt.Rows[0]["Datasituacao_Dist"]);
            }
            else
            {
                cadastroSituacaoDto.SituacaoDist = "";
                //cadastroSituacaoDto.DatasituacaoDist = "";
            }

            if (sit4.Rows.Count > 0)
            {
                cadastroSituacaoDto.SituacaoRt = sit4.Rows[0]["Descricao"].ToString()!.ToUpper();
                cadastroSituacaoDto.DatasituacaoRt = Convert.ToDateTime(resultDt.Rows[0]["Datasituacao_RT"]);
            }
            else
            {
                cadastroSituacaoDto.SituacaoRt = "";
                //cadastroSituacaoDto.DatasituacaoRt = "";
            }

            //if (!string.IsNullOrEmpty(cadastroSituacaoDto.DataSituacaoRec) &&
            //    !string.IsNullOrEmpty(cadastroSituacaoDto.DatasituacaoRt))
            //{
            //    if (Convert.ToDateTime(cadastroSituacaoDto.DataSituacaoRec) >
            //        Convert.ToDateTime(cadastroSituacaoDto.DatasituacaoRt))
            //    {
            //        cadastroSituacaoDto.SituacaoRt = "";
            //        //cadastroSituacaoDto.DatasituacaoRt = "";
            //    }
            //}
            if (Convert.ToDateTime(cadastroSituacaoDto.DataSituacaoRec) >
                Convert.ToDateTime(cadastroSituacaoDto.DatasituacaoRt))
            {
                cadastroSituacaoDto.SituacaoRt = "";
                //cadastroSituacaoDto.DatasituacaoRt = "";
            }

            return cadastroSituacaoDto;

            #endregion
        }

        private string GetBd(string bd)
        {
            var provincia = string.Empty;
            if (bd == "Cabo Delgado")
            {
                provincia = "CaboDelgado";
            }
            else if (bd == "Niassa")
            {
                provincia = "Niassa";
            }
            else if (bd == "Nampula")
            {
                provincia = "Nampula";
            }
            else if (bd == "Zambezia")
            {
                provincia = "Zambezia";
            }
            else if (bd == "Tete")
            {
                provincia = "Tete";
            }
            else if (bd == "Manica")
            {
                provincia = "Manica";
            }
            else if (bd == "Sofala")
            {
                provincia = "Sofala";
            }
            else if (bd == "Inhambane")
            {
                provincia = "Inhambane";
            }
            else if (bd == "Gaza")
            {
                provincia = "Gaza";
            }
            else if (bd == "Provincia de Maputo")
            {
                provincia = "MaputoProvincia";
            }
            else if (bd == "Cidade de Maputo")
            {
                provincia = "MaputoCidade";
            }

            return provincia;
        }

        private List<CadastroDto> GetDataCadastros(DataTable table)
        {
            var listCadastro = new List<CadastroDto>();
            foreach (DataRow dr in table.Rows)
            {
                var cadastro = new CadastroDto();
                cadastro.Nim = Convert.ToInt32(dr["nim"]);
                cadastro.Nome = dr["nome"].ToString();
                cadastro.Nomepai = dr["nomepai"].ToString();
                cadastro.Nomemae = dr["nomemae"].ToString();
                cadastro.Sexo = dr["sexo"].ToString();
                cadastro.SituacaoRec = Convert.ToInt32(dr["Situacao_Rec"]);
                cadastro.DatasituacaoRec = Convert.ToDateTime(dr["Datasituacao_Rec"]);
                cadastro.SituacaoClass = Convert.ToInt32(dr["Situacao_Class"]);
                cadastro.DatasituacaoClass = Convert.ToDateTime(dr["Datasituacao_Class"]);              
                cadastro.SituacaoDist = Convert.ToInt32(dr["Situacao_Dist"]);
                cadastro.DatasituacaoDist = Convert.ToDateTime(dr["Datasituacao_Dist"]);
                cadastro.SituacaoRt = Convert.ToInt32(dr["Situacao_RT"]);
                cadastro.DatasituacaoRt = Convert.ToDateTime(dr["Datasituacao_RT"]);
                cadastro.Datanascimento = Convert.ToDateTime(dr["Datanascimento"]);
                listCadastro.Add(cadastro);

            }
            return listCadastro;
        }

        private string GetSenha(string login)
        {
            try
            {
                var usuarDto = _usuarService.GetUsuarByLoginObject(login).Result;

                var txtKeys = TxtKeys.Key().Trim();
                var password = EncryptDecrypt.RsaDecription(usuarDto.Password, txtKeys);
                return password;
            }
            catch
            {
                throw new TaskCanceledException("Erro");
            }
        }
    }
}

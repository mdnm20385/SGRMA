using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class PcsService : IPcsService
    {
        private readonly IGenericRepository<Pic> _picRepository;
        private readonly IGenericRepository<Mancebo> _manceboRepository;
        private readonly IGenericRepository<Psicot> _psicotRepository;
        private readonly IGenericRepository<ExmeMedicAux> _exmeMedicAuxRepository;
        private readonly IGenericRepository<Orient> _orientRepository; 
        private readonly IGenericRepository<Junta> _juntaRepository;
        private readonly IGenericRepository<Manclingua> _manclinguaRepository;
        private readonly IGenericRepository<ConheTecnico> _conheTecnicoRepository;
        private readonly IGenericRepository<ConheDesportivo> _conheDesportivoRepository;
        private readonly IProvService _provService;
        private readonly IRecenService _recenService;
        private readonly IDistritoService _distritoService;
        private readonly IPostoAdministrativoService _padService;
        private readonly IAuxiliarService _auxiliarService;
        private readonly IUnidadeService _unidadeService;
        private readonly ISitService _sitService;

        private readonly IMapper _mapper;

        public PcsService(IGenericRepository<Pic> picRepository, IMapper mapper, IGenericRepository<Mancebo> manceboRepository, IProvService provService, IRecenService recenService, IDistritoService distritoService, IAuxiliarService auxiliarService, IUnidadeService unidadeService, ISitService sitService, IPostoAdministrativoService padService, IGenericRepository<Psicot> psicotRepository, IGenericRepository<ExmeMedicAux> exmeMedicAuxRepository, IGenericRepository<Orient> orientRepository, IGenericRepository<Junta> juntaRepository, IGenericRepository<Manclingua> manclinguaRepository, IGenericRepository<ConheTecnico> conheTecnicoRepository, IGenericRepository<ConheDesportivo> conheDesportivoRepository)
        {
            _picRepository = picRepository;
            _mapper = mapper;
            _manceboRepository = manceboRepository;
            _provService = provService;
            _recenService = recenService;
            _distritoService = distritoService;
            _auxiliarService = auxiliarService;
            _unidadeService = unidadeService;
            _sitService = sitService;
            _padService = padService;
            _psicotRepository = psicotRepository;
            _exmeMedicAuxRepository = exmeMedicAuxRepository;
            _orientRepository = orientRepository;
            _juntaRepository = juntaRepository;
            _manclinguaRepository = manclinguaRepository;
            _conheTecnicoRepository = conheTecnicoRepository;
            _conheDesportivoRepository = conheDesportivoRepository;
        }

        public async Task<List<PicDto>> Lista()
        {
            try
            {
                var picMancebo = await _picRepository.Consultar();
                return _mapper.Map<List<PicDto>>(picMancebo.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaginationResponse<List<PcsManceboDto>>> GetPics(string nimNome, int currentNumber, int pagesize)
        {
            try
            {
                int maxPageSize = 50;
                pagesize = pagesize < maxPageSize ? pagesize : maxPageSize;

                int skip = (currentNumber - 1) * pagesize;
                int take = pagesize;

                var qry = string.Empty;



                if (!string.IsNullOrEmpty(nimNome))
                {
                    if (CheckIntOrString(nimNome))
                    {
                        qry = $@"
                                select count(*) from pics p join mancebo m on p.mancchave=m.mancchave where centro=0 and lTrim(rTrim(situacao))<>'Pronto a Classificar' and p.nim ={nimNome}

                                select * from pics p join mancebo m on p.mancchave=m.mancchave where centro=0 and lTrim(rTrim(situacao))<>'Pronto a Classificar' and p.nim ={nimNome}
                                order by p.nome 
                                OFFSET {skip} rows FETCH NEXT {take} rows only";
                    }
                    else
                    {
                        qry = $@"
                                select count(*) from pics p join mancebo m on p.mancchave=m.mancchave where centro=0 and lTrim(rTrim(situacao))<>'Pronto a Classificar' and lTrim(rTrim(p.nome)) like '%{nimNome}%'

                                select * from pics p join mancebo m on p.mancchave=m.mancchave where centro=0 and lTrim(rTrim(situacao))<>'Pronto a Classificar' and lTrim(rTrim(p.nome)) like '%{nimNome}%'
                                order by p.nome 
                                OFFSET {skip} rows FETCH NEXT {take} rows only";
                    }
                }
                else
                {
                    qry = $@"
                            select count(*) from pics p join mancebo m on p.mancchave=m.mancchave where centro=0 and lTrim(rTrim(situacao))='Conscrito' 

                            select * from pics p join mancebo m on p.mancchave=m.mancchave where centro=0 and lTrim(rTrim(situacao))='Conscrito'
                            order by p.nome 
                            OFFSET {skip} rows FETCH NEXT {take} rows only";
                }


                var manceboDt = await _manceboRepository.GetObjectPagination(currentNumber, pagesize, qry);
                var result = ConvertToPaginationPicDto(manceboDt);
                return await result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<PaginationResponse<List<PcsManceboDto>>> ConvertToPaginationPicDto(DAL.Repository.PaginationResponse<List<Mancebo>> mancebo)
        {
            var data = GetConvertToMancDto(mancebo.Data);

            var result = new PaginationResponse<List<PcsManceboDto>>(mancebo.TotalCount, data, mancebo.CurrentPageNumber, mancebo.PageSize);

            return result;
        }

        private List<PcsManceboDto> GetConvertToMancDto(List<Mancebo> manceboData)
        {
            var listMancebos = new List<PcsManceboDto>();

            foreach (var mancebo in manceboData)
            {
                var manceboDto = GetMancebo(mancebo);
                listMancebos.Add(manceboDto);
            }
            return listMancebos;
        }

        private PcsManceboDto GetMancebo(Mancebo mancebo)
        {
            var pcsManc = new PcsManceboDto();
            pcsManc.Codmanc = mancebo.Codmanc;
            pcsManc.Mancchave = mancebo.Mancchave;
            pcsManc.Cprm = mancebo.Cprm;
            pcsManc.Nome = mancebo.Nome;
            pcsManc.Sexo = mancebo.Sexo;
            pcsManc.Altura = mancebo.Altura;
            pcsManc.Estcivil = mancebo.Estcivil;
            pcsManc.Peso = mancebo.Peso;
            pcsManc.Pai = mancebo.Pai;
            pcsManc.Mae = mancebo.Mae;
            pcsManc.Filhos = mancebo.Filhos;
            pcsManc.Calcado = mancebo.Calcado;
            pcsManc.Nim = mancebo.Nim;
            pcsManc.Idadincorp = mancebo.Idadincorp;
            pcsManc.Volunt = mancebo.Volunt;
            pcsManc.Anoincorp = mancebo.Anoincorp.ToString(CultureInfo.InvariantCulture);
            pcsManc.Encfamil = mancebo.Encfamil;
            pcsManc.Tipconvoc = mancebo.Tipconvoc;
            pcsManc.Obsidade = mancebo.Obsidade;
            pcsManc.Datanasc = mancebo.Datanasc;
            pcsManc.Qcriou = mancebo.Qcriou;
            pcsManc.Qcdatahora = mancebo.Qcdatahora;
            pcsManc.Qalterou = mancebo.Qalterou;
            pcsManc.Qadatahora = mancebo.Qadatahora;
            pcsManc.Recens = mancebo.Recens;
            pcsManc.Mpais = mancebo.Mpais;
            pcsManc.Codmpais = mancebo.Codmpais;
            pcsManc.Mprov = mancebo.Mprov;
            pcsManc.Codmprov = mancebo.Codmprov;
            pcsManc.Mdist = mancebo.Mdist;
            pcsManc.Codmdist = mancebo.Codmdist;
            pcsManc.Mpadm = mancebo.Mpadm;
            pcsManc.Codmpadm = mancebo.Codmpadm;
            pcsManc.Mlocalid = mancebo.Mlocalid;
            pcsManc.Codmlocalid = mancebo.Codmlocalid;
            pcsManc.Npais = mancebo.Npais;
            pcsManc.Codnpais = mancebo.Codnpais;
            pcsManc.Nprov = mancebo.Nprov;
            pcsManc.Codnprov = mancebo.Codnprov;
            pcsManc.Ndist = mancebo.Ndist;
            pcsManc.Codndist = mancebo.Codndist;
            pcsManc.Npadm = mancebo.Npadm;
            pcsManc.Codnpadm = mancebo.Codnpadm;
            pcsManc.Nlocalid = mancebo.Nlocalid;
            pcsManc.Codnlocalid = mancebo.Codnlocalid;
            pcsManc.Prpais = mancebo.Prpais;
            pcsManc.Codprpais = mancebo.Codprpais;
            pcsManc.Prprov = mancebo.Prprov;
            pcsManc.Codprprov = mancebo.Codprprov;
            pcsManc.Prdist = mancebo.Prdist;
            pcsManc.Codprdist = mancebo.Codprdist;
            pcsManc.Prpadm = mancebo.Prpadm;
            pcsManc.Codprpadm = mancebo.Codprpadm;
            pcsManc.Prlocalid = mancebo.Prlocalid;
            pcsManc.Codprlocalid = mancebo.Codprlocalid;
            pcsManc.Gruposang = mancebo.Gruposang;
            pcsManc.Morada = mancebo.Morada;
            pcsManc.Morquart = mancebo.Morquart;
            pcsManc.Morncasa = mancebo.Morncasa;
            pcsManc.Pais = mancebo.Pais;
            pcsManc.Nacional = mancebo.Nacional;
            pcsManc.Nascpd = mancebo.Nascpd;
            pcsManc.Codnpad = mancebo.Codnpad;
            pcsManc.Nasclocalid = mancebo.Nasclocalid;
            pcsManc.Nascquart = mancebo.Nascquart;
            pcsManc.Telef = mancebo.Telef;
            pcsManc.Email = mancebo.Email;
            pcsManc.Telef2 = mancebo.Telef2;
            pcsManc.Nuit = mancebo.Nuit;
            pcsManc.Situacao = mancebo.Situacao;
            pcsManc.Codsit = mancebo.Codsit;
            pcsManc.Niveltec = mancebo.Niveltec;
            pcsManc.Codnivel = mancebo.Codnivel;
            pcsManc.Conjugue = mancebo.Conjugue;
            pcsManc.Bi = mancebo.Bi;
            pcsManc.Talao = mancebo.Talao;
            pcsManc.CeduloPessoal = mancebo.CeduloPessoal;
            pcsManc.Gsangue = mancebo.Gsangue;
            pcsManc.FotoMacebo = mancebo.FotoMacebo;
            pcsManc.Turno = mancebo.Turno;
            pcsManc.Cibm = mancebo.Cibm;
            pcsManc.Curso = mancebo.Curso;
            pcsManc.Codcprm = mancebo.Codcprm;
            pcsManc.Destino = mancebo.Destino;
            pcsManc.Teste = mancebo.Teste;
            pcsManc.Opcaoanoincorporacao = mancebo.Opcaoanoincorporacao;
            pcsManc.OrgaoStamp = mancebo.OrgaoStamp;
            pcsManc.OrgaoDescricao = mancebo.OrgaoDescricao;
            pcsManc.UnidadeOrgaoStamp = mancebo.UnidadeOrgaoStamp;
            pcsManc.UnidadeDescricao = mancebo.UnidadeDescricao;
            pcsManc.Anodesmobilizacao = mancebo.Anodesmobilizacao.ToString(CultureInfo.InvariantCulture);
            pcsManc.OrdemServico = mancebo.OrdemServico;
            pcsManc.UnidadeSen = mancebo.UnidadeSen;
            pcsManc.Patente = mancebo.Patente;
            pcsManc.EspecialidadeMilitar = mancebo.EspecialidadeMilitar;
            pcsManc.Celula = mancebo.Celula;
            pcsManc.Psicot = GetPsicot(mancebo.Nim);
            pcsManc.ExmeMedicAux = GetExmeMedicAux(mancebo.Nim, pcsManc.Altura, pcsManc.Peso);
            pcsManc.Orient = GetOrient(mancebo.Nim);
            pcsManc.Junta = GetJunta(mancebo.Nim);
            pcsManc.Manclingua = GetMancLingua(mancebo.Mancchave);
            pcsManc.ConheTecnico = GetConheTecnico(mancebo.Mancchave);
            pcsManc.ConheDesportivo = GetConheDesportivo(mancebo.Mancchave);
            return pcsManc;
        }

        private List<PsicotDto> GetPsicot(long nim)
        {
            var psicotlist = new List<PsicotDto>();
            var qryPicschave = $"select picschave from pics where nim='{nim}'";
            var picschave = _picRepository.GetDataTable(qryPicschave).Result;
            if (picschave.Rows.Count > 0)
            {
                var qry = $"select * from psicot where picschave='{picschave.Rows[0][0]}'";
                var psicotDt = _picRepository.GetDataTable(qry).Result;
                foreach (DataRow dr in psicotDt.Rows)
                {
                    var psicot = new PsicotDto();
                    psicot.Codpsic = dr["codpsic"].ToString();
                    psicot.Psicotchave = dr["psicotchave"].ToString();
                    psicot.Sinc = dr["sinc"].ToString();
                    psicot.Dit = dr["dit"].ToString();
                    psicot.Prenpsic = dr["prenpsic"].ToString();
                    psicot.Aritm = dr["aritm"].ToString();
                    psicot.Calig = dr["calig"].ToString();
                    psicot.DataReal = Convert.ToDateTime(dr["dataReal"]).ToString("dd/MM/yyyy");
                    psicot.Picschave = dr["picschave"].ToString();
                    psicot.NomeControlador = dr["nomeControlador"].ToString();
                    psicot.ProvRealizacao = dr["provRealizacao"].ToString();
                    psicot.DistRealizacao = dr["distRealizacao"].ToString();
                    psicot.Cprm = dr["cprm"].ToString();
                    psicot.ProvPsicotecnicochave = _provService.GetProvDesc(psicot.Cprm).Provchave;
                    psicot.Psicotecnicochave = _recenService.GetRecenseadorByNome(psicot.NomeControlador).Result!.Trim();
                    //psicot.No = _recenService.GetRecenseadorNoByNome(psicot.NomeControlador).Result;
                    psicot.ProvRealizachave = _provService.GetProvDesc(psicot.ProvRealizacao).Provchave;
                    psicot.DistRealizachave = _distritoService.GetDistchave(psicot.DistRealizacao).Result;
                    psicotlist.Add(psicot);

                }


            }
            else
            {
                return psicotlist;
            }
            return psicotlist;
        }

        private List<ExmeMedicAuxDto> GetExmeMedicAux(long nim, string altura, decimal peso)
        {
            var exmeMedicAuxlist = new List<ExmeMedicAuxDto>();
            var qryPicschave = $"select picschave from pics where nim='{nim}'";
            var picschave = _picRepository.GetDataTable(qryPicschave).Result;
            if (picschave.Rows.Count > 0)
            {
                var qry = $"select * from exmeMedicAux where picschave='{picschave.Rows[0][0]}'";
                var psicotDt = _picRepository.GetDataTable(qry).Result;
                foreach (DataRow dr in psicotDt.Rows)
                {
                    var exmeMedic = new ExmeMedicAuxDto();
                    exmeMedic.ExmeMedicAuxchave = dr["exmeMedicAuxchave"].ToString();
                    exmeMedic.Obesidade = dr["obesidade"].ToString();
                    exmeMedic.Desnutricao = dr["desnutricao"].ToString();
                    exmeMedic.AcuidOdsemOcu = dr["acuidOdsemOcu"].ToString();
                    exmeMedic.AcuidOdcomOcu = dr["acuidOdcomOcu"].ToString();
                    exmeMedic.AcuidOesemOcu = dr["acuidOesemOcu"].ToString();
                    exmeMedic.AcuidOecomOcu = dr["acuidOecomOcu"].ToString();
                    exmeMedic.AcuidAmbSemOcu = dr["acuidAmbSemOcu"].ToString();
                    exmeMedic.AcuidAmbComOcu = dr["acuidAmbComOcu"].ToString();
                    exmeMedic.SensCromet = dr["sensCromet"].ToString();
                    if (dr["fonacao"].ToString()=="S")
                    {
                        exmeMedic.Fonacao = "1";
                    }
                    if (dr["acuiAudt"].ToString() == "S")
                    {
                        exmeMedic.AcuiAudt = "1";
                    }

                    exmeMedic.ExamDent = dr["examDent"].ToString();
                    exmeMedic.PulsoRepouso = dr["pulsoRepouso"].ToString();
                    exmeMedic.PulsoAposEsfor = dr["pulsoAposEsfor"].ToString();
                    exmeMedic.Pulso1AposEsforc = dr["pulso1AposEsforc"].ToString();
                    exmeMedic.PressRepoMax = dr["pressRepoMax"].ToString();
                    exmeMedic.PressRepoMin = dr["pressRepoMin"].ToString();
                    exmeMedic.PressApoEfMax = dr["pressApoEfMax"].ToString();
                    exmeMedic.PressApoEfMin = dr["pressApoEfMin"].ToString();
                    exmeMedic.LesoesActuais = dr["lesoesActuais"].ToString();
                    exmeMedic.CotasMedicasS = dr["cotasMedicasS"].ToString();
                    exmeMedic.CotasMedicasI = dr["cotasMedicasI"].ToString();
                    exmeMedic.CotasMedicasV = dr["cotasMedicasV"].ToString();
                    exmeMedic.CotasMedicasA = dr["cotasMedicasA"].ToString();
                    exmeMedic.CotasMedicasG = dr["cotasMedicasG"].ToString();
                    exmeMedic.CotasMedicasE = dr["cotasMedicasE"].ToString();
                    exmeMedic.ConsultHospital = dr["consultHospital"].ToString();
                    exmeMedic.PropostResulMed = dr["propostResulMed"].ToString();
                    exmeMedic.PropostAutiliz = dr["propostAutiliz"].ToString();
                    exmeMedic.PormenorizExame = dr["pormenorizExame"].ToString();
                    exmeMedic.NomeMedico = dr["nomeMedico"].ToString();
                    exmeMedic.Picschave = dr["picschave"].ToString();
                    exmeMedic.Cprm = dr["cprm"].ToString();
                    if (peso.ToString(CultureInfo.InvariantCulture) == "0.000")
                    {
                        exmeMedic.Peso = "00.00";
                    }
                    else
                    {
                        exmeMedic.Peso = peso.ToString();
                    }
                    exmeMedic.Altura = altura;
                    exmeMedic.ProvExmeMedicAuxchave = _provService.GetProvDesc(exmeMedic.Cprm).Provchave;
                    exmeMedic.Medicochave = _recenService.GetRecenseadorByNome(exmeMedic.NomeMedico).Result;
                    if (exmeMedic.SensCromet == "S")
                    {
                        exmeMedic.SensCromet = "1";
                    }
                    exmeMedicAuxlist.Add(exmeMedic);

                }


            }
            else
            {
                return exmeMedicAuxlist;
            }
            return exmeMedicAuxlist;
        }

        private List<OrientDto> GetOrient(long nim)
        {
            var orientlist = new List<OrientDto>();
            var qryPicschave = $"select picschave from pics where nim='{nim}'";
            var picschave = _picRepository.GetDataTable(qryPicschave).Result;
            if (picschave.Rows.Count > 0)
            {
                var qry = $"select * from Orient where picschave='{picschave.Rows[0][0]}'";
                var psicotDt = _picRepository.GetDataTable(qry).Result;
                foreach (DataRow dr in psicotDt.Rows)
                {
                    var oriebt = new OrientDto();
                    oriebt.Orientchave = dr["orientchave"].ToString();
                    oriebt.Orientacao = dr["orientacao"].ToString();
                    oriebt.AreaUtiliz = dr["areaUtiliz"].ToString();
                    oriebt.ResultadClassific = dr["resultadClassific"].ToString();
                    oriebt.DataprovComp = Convert.ToDateTime(dr["dataprovComp"]).ToString("dd/MM/yyyy");
                    oriebt.EspcialdadOrient = dr["espcialdadOrient"].ToString();
                    oriebt.EspPossEspecialdad = dr["espPossEspecialdad"].ToString();
                    oriebt.EspPossEspecialdadUm = dr["espPossEspecialdadUm"].ToString();
                    oriebt.EspPossEspecialdadDois = dr["espPossEspecialdadDois"].ToString();
                    oriebt.EspPossEscalaoUm = dr["espPossEscalaoUm"].ToString();
                    oriebt.EspPossEscalaoDois = dr["espPossEscalaoDois"].ToString();
                    oriebt.EspPossEscalao = dr["espPossEscalao"].ToString();
                    oriebt.UnidadPref = dr["unidadPref"].ToString();
                    oriebt.EspecialdadPrefer = dr["especialdadPrefer"].ToString();
                    oriebt.TurnoIncorp = dr["turnoIncorp"].ToString();
                    oriebt.RamsForcArmad = dr["ramsForcArmad"].ToString();
                    oriebt.ForcEspec = dr["forcEspec"].ToString();
                    oriebt.ReEntrevJustContIndc = dr["reEntrevJustContIndc"].ToString();
                    oriebt.CodOfOrient = dr["codOfOrient"].ToString();
                    oriebt.NomeOfOrient = dr["nomeOfOrient"].ToString();
                    oriebt.Picschave = dr["picschave"].ToString();
                    oriebt.Cprm = dr["cprm"].ToString();
                    oriebt.ProvOrientchave = _provService.GetProvDesc(oriebt.Cprm).Provchave;
                    oriebt.Orientadorchave = _recenService.GetRecenseadorByNome(oriebt.NomeOfOrient).Result;
                    oriebt.ResultClassificachave = _auxiliarService.GetAuxiliarChaveByDesc(oriebt.ResultadClassific).Result;
                    oriebt.AreaUtilizacaochave = _auxiliarService.GetAuxiliarChaveByDesc(oriebt.AreaUtiliz).Result;
                    oriebt.UnidadePreferchave = _unidadeService.GetUnidadechave(oriebt.UnidadPref).Result;
                    oriebt.EspecialidadePreferchave = _sitService.GetSitDescChave(oriebt.EspecialdadPrefer).Result;
                    oriebt.TurnoIncorporachave = _auxiliarService.GetAuxiliarChaveByDesc(oriebt.TurnoIncorp).Result;
                    oriebt.RamoForcaArmadachave = _unidadeService.GetUnidadechave(oriebt.RamsForcArmad).Result;
                    oriebt.ForcaEspeciaischave = _sitService.GetSitDescChave(oriebt.ForcEspec).Result;
                    orientlist.Add(oriebt);

                }


            }
            else
            {
                return orientlist;
            }
            return orientlist;
        }

        private List<JuntaDto> GetJunta(long nim)
        {
            var juntalist = new List<JuntaDto>();
            var qryPicschave = $"select picschave from pics where nim='{nim}'";
            var picschave = _picRepository.GetDataTable(qryPicschave).Result;
            if (picschave.Rows.Count > 0)
            {
                var qry = $"select * from Junta where picschave='{picschave.Rows[0][0]}'";
                var juntaDt = _picRepository.GetDataTable(qry).Result;
                foreach (DataRow dr in juntaDt.Rows)
                {
                    var juntaDto = new JuntaDto();
                    juntaDto.Juntachave = dr["juntachave"].ToString();
                    juntaDto.Nome = dr["nome"].ToString();
                    juntaDto.Funcao = dr["funcao"].ToString();
                    juntaDto.Picschave = dr["picschave"].ToString();
                    juntaDto.Cprm = _recenService.GetCprmByNome(juntaDto.Nome).Result;
                    juntaDto.ProvJuntachave = _provService.GetProvDesc(juntaDto.Cprm).Provchave;
                    juntaDto.PresidJuntahave = _recenService.GetRecenseadorByNome(juntaDto.Nome).Result;
                    juntaDto.Funcaochave = GetFuncao(juntaDto.Funcao);
                    juntalist.Add(juntaDto);

                }


            }
            else
            {
                return juntalist;
            }
            return juntalist;
        }

        private string GetFuncao(string funcao)
        {
            if (!string.IsNullOrEmpty(funcao))
            {
                var qry = $"select * from sit where lTrim(rTrim(descricao))='{funcao.Trim()}'";
                var funcDt = _picRepository.GetDataTable(qry).Result;
                return funcDt.Rows.Count > 0 ? funcDt.Rows[0]["sitchave"].ToString()!.Trim() : "";
            }
            else
            {
                return "";
            }
        }

        private List<ManclinguaDto> GetMancLingua(string mancchave)
        {
            var manlingList = new List<ManclinguaDto>();
            var qry = $"select * from Manclingua where lTrim(rTrim(mancchave)) ='{mancchave.Trim()}'";
            var linguaDt = _manceboRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in linguaDt.Rows)
            {
                var manclingua = new ManclinguaDto();
                manclingua.Lingua = dr["lingua"].ToString();
                manclingua.Linguachave = _sitService.GetSitDescChave(dr["lingua"].ToString()).Result;
                manclingua.Fala = dr["fala"].ToString();
                manclingua.Falachave = _sitService.GetSitDescChave(dr["fala"].ToString()).Result;
                manclingua.Leitura = dr["leitura"].ToString();
                manclingua.Leiturachave = _sitService.GetSitDescChave(dr["leitura"].ToString()).Result;
                manclingua.Escrita = dr["escrita"].ToString();
                manclingua.Escritachave = _sitService.GetSitDescChave(dr["escrita"].ToString()).Result;
                manclingua.Comp = dr["comp"].ToString();
                manclingua.Compchave = _sitService.GetSitDescChave(dr["comp"].ToString()).Result;
                manclingua.Materna = Convert.ToBoolean(dr["materna"]);
                manclingua.Manclinguastamp = dr["manclinguastamp"].ToString();
                manclingua.Mancchave = dr["mancchave"].ToString();
                manlingList.Add(manclingua);
            }

            return manlingList;
        }

        private List<ConheTecnicoDto> GetConheTecnico(string mancchave)
        {
            var conheTecnicoList = new List<ConheTecnicoDto>();
            var qry = $"select conheTecnicochave,nome, instituicao,datainicio,convert(datetime,datafim,105) as datafim,mancchave from conheTecnico where  lTrim(rTrim(mancchave)) ='{mancchave.Trim()}'";
            var conheTecnicoDt = _manceboRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in conheTecnicoDt.Rows)
            {
                var conheTecnico = new ConheTecnicoDto();
                conheTecnico.ConheTecnicochave = dr["conheTecnicochave"].ToString();
                conheTecnico.Nome = dr["nome"].ToString();
                conheTecnico.Instituicao = dr["instituicao"].ToString();
                conheTecnico.Datainicio = Convert.ToDateTime(dr["datainicio"]).ToString(CultureInfo.InvariantCulture);
                conheTecnico.Datafim = Convert.ToDateTime(dr["datafim"]).ToString(CultureInfo.InvariantCulture);
                conheTecnico.Mancchave = dr["mancchave"].ToString();
                conheTecnico.ConheTecchave = _sitService.GetSitDescChave(conheTecnico.Nome).Result;
                conheTecnicoList.Add(conheTecnico);
            }

            return conheTecnicoList;
        }

        private List<ConheDesportivoDto> GetConheDesportivo(string mancchave)
        {
            var conheDesportList = new List<ConheDesportivoDto>();
            var qry = $"select conheDesportivochave,nomeDesporto,instituicao,datainicio,convert(datetime,datafim,105) as datafim,mancchave from conheDesportivo where lTrim(rTrim(mancchave)) ='{mancchave.Trim()}'";
            var conheTecnicoDt = _manceboRepository.GetDataTable(qry).Result;
            foreach (DataRow dr in conheTecnicoDt.Rows)
            {
                var conheDesport = new ConheDesportivoDto();
                conheDesport.ConheDesportivochave = dr["conheDesportivochave"].ToString();
                conheDesport.NomeDesporto = dr["nomeDesporto"].ToString();
                conheDesport.Instituicao = dr["instituicao"].ToString();
                conheDesport.Datainicio = Convert.ToDateTime(dr["datainicio"]).ToString(CultureInfo.InvariantCulture);
                conheDesport.Datafim = Convert.ToDateTime(dr["datafim"]).ToString(CultureInfo.InvariantCulture);
                conheDesport.Mancchave = dr["mancchave"].ToString();
                conheDesport.ConheDesportchave = _sitService.GetSitDescChave(conheDesport.NomeDesporto).Result;
                conheDesportList.Add(conheDesport);
            }

            return conheDesportList;
        }


        private string GetPicschave(long nim)
        {
            var qry = $"select picschave from pics where nim={nim}";
            var picDt = _picRepository.GetDataTable(qry).Result;
            return picDt.Rows[0]["picschave"].ToString();
        }
        



        public async Task<PicDto> Criar(PicDto modelo)
        {
            try
            {
                var picCriado = await _picRepository.Criar(_mapper.Map<Pic>(modelo));
                if (string.IsNullOrEmpty(picCriado.Mancchave))
                {
                    throw new TaskCanceledException("Nao foi possivel criar pcs");
                }

                var query = await _picRepository.Consultar(u => u.Picschave == picCriado.Picschave);
                picCriado = query.First();

                return _mapper.Map<PicDto>(picCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(PicDto modelo)
        {
            try
            {
                var model = GetModelPicMancebo(modelo);
                //var picModelo = _mapper.Map<Pic>(model);
                var picEncontrado = await _picRepository.Obter(u => u.Picschave == model.Picschave);
                if (picEncontrado == null)
                {
                    throw new TaskCanceledException("Mancebo não existe");
                }
                
                #region Passagem de Parametros

                picEncontrado.Codpics = model.Codpics;
                picEncontrado.Picschave = model.Picschave;
                picEncontrado.PassouPcs = model.PassouPcs;
                picEncontrado.Qalterou = model.Qalterou;
                picEncontrado.Qadatahora = model.Qadatahora;
                //picEncontrado.Cprm = model.Cprm;
                //picEncontrado.Mancchave = model.Mancchave;
                //picEncontrado.Nim = model.Nim;
                //picEncontrado.Nome = model.Nome;
                //picEncontrado.Centro = model.Centro;
                //picEncontrado.TipoConvocacao = model.TipoConvocacao;
                //picEncontrado.Datapres = model.Datapres;
                //picEncontrado.PassouPcs = model.PassouPcs;
                //picEncontrado.Prprov = model.Prprov;
                //picEncontrado.Codprprov = model.Codprprov;
                //picEncontrado.Prdist = model.Prdist;
                //picEncontrado.Codprdist = model.Codprdist;
                //picEncontrado.Prpadm = model.Prpadm;
                //picEncontrado.Codprpadm = model.Codprpadm;
                //picEncontrado.Prlocalid = model.Prlocalid;
                //picEncontrado.Codprlocalid = model.Codprlocalid;
                picEncontrado.Especialdad = model.Especialdad;
                #endregion

                using (var dbtransaction = _manceboRepository.ReturnDataBaseContext().BeginTransaction())
                {
                    try
                    {
                        bool resposta = await _picRepository.Editar(picEncontrado);
                        if (!resposta)
                        {
                            throw new TaskCanceledException("Não foi possivel actualizar provas de classificação e selecção");
                        }
                        else
                        {
                            #region Mancebo

                            if (model.MancchaveNavigation != null)
                            {
                                var manceboModelo = _mapper.Map<Mancebo>(model.MancchaveNavigation);
                                var manceboEncontrado = await _manceboRepository.Obter(u => u.Mancchave == manceboModelo.Mancchave);
                                if (manceboEncontrado == null)
                                {
                                    throw new TaskCanceledException("Mancebo não existe");
                                }

                                #region Passagem de Parametros

                                manceboEncontrado.Mancchave = model.MancchaveNavigation.Mancchave;
                                manceboEncontrado.Morada = model.MancchaveNavigation.Morada ?? "";
                                manceboEncontrado.Nim = Convert.ToInt64(GetManc(model.MancchaveNavigation.Mancchave).Rows[0]["nim"]);
                                manceboEncontrado.Mprov = _provService.GetProvByChave(modelo.Mprovchave).Descricao ?? "";
                                manceboEncontrado.Codmprov = _provService.GetProvByChave(modelo.Mprovchave).Codprov;
                                manceboEncontrado.Mdist = _distritoService.GetDistByChave(modelo.Mdistchave).Descricao ?? "";
                                manceboEncontrado.Codmdist = _distritoService.GetDistByChave(modelo.Mdistchave).Coddist;
                                manceboEncontrado.Mpadm = _padService.GetPadByChave(modelo.Mpadchave).Pad ?? "";
                                manceboEncontrado.Codmpadm = _padService.GetPadByChave(modelo.Mpadchave).Codpad;
                                manceboEncontrado.Morquart = model.MancchaveNavigation.Morquart ?? "";
                                manceboEncontrado.Morncasa = model.MancchaveNavigation.Morncasa ?? "";
                                manceboEncontrado.Nacional = model.MancchaveNavigation.Nacional ?? "";
                                manceboEncontrado.Altura = model.MancchaveNavigation.Altura;
                                manceboEncontrado.Estcivil = model.MancchaveNavigation.Estcivil ?? "";
                                manceboEncontrado.Filhos = model.MancchaveNavigation.Filhos;
                                manceboEncontrado.Calcado = model.MancchaveNavigation.Calcado ?? "";
                                manceboEncontrado.Telef = model.MancchaveNavigation.Telef;
                                manceboEncontrado.Telef2 = model.MancchaveNavigation.Telef2;
                                manceboEncontrado.Email = model.MancchaveNavigation.Email ?? "";
                                manceboEncontrado.Nuit = model.MancchaveNavigation.Nuit;
                                manceboEncontrado.Cprm = model.MancchaveNavigation.Cprm ?? "";
                                manceboEncontrado.Peso = model.MancchaveNavigation.Peso;
                                manceboEncontrado.Qalterou = model.MancchaveNavigation.Qalterou;
                                manceboEncontrado.Qadatahora = model.MancchaveNavigation.Qadatahora;
                                manceboEncontrado.Situacao = model.MancchaveNavigation.Situacao;
                                
                                bool respostaMancebo = await _manceboRepository.Editar(manceboEncontrado);
                                if (respostaMancebo)
                                {
                                }
                                #endregion

                            }

                            #endregion
                            
                            #region Psicotecnico

                            if (model.Psicots != null && model.Psicots.Count > 0)
                            {
                                var psicotModeloList = _mapper.Map<List<Psicot>>(model.Psicots);
                                foreach (var psicot in psicotModeloList)
                                {
                                    var psicotEncontrado = await _psicotRepository.Obter(u => u.Psicotchave == psicot.Psicotchave);
                                    if (!string.IsNullOrEmpty(psicot.Psicotchave) && psicotEncontrado != null)
                                    {
                                        psicotEncontrado.Picschave = psicot.Picschave;
                                        psicotEncontrado.Codpsic = psicot.Codpsic;
                                        psicotEncontrado.Cprm = psicot.Cprm;
                                        psicotEncontrado.NomeControlador = psicot.NomeControlador;
                                        psicotEncontrado.Sinc = psicot.Sinc;
                                        psicotEncontrado.Prenpsic = psicot.Prenpsic;
                                        psicotEncontrado.Aritm = psicot.Aritm;
                                        psicotEncontrado.Dit = psicot.Dit;
                                        psicotEncontrado.Calig = psicot.Calig;
                                        psicotEncontrado.DataReal = psicot.DataReal;
                                        psicotEncontrado.ProvRealizacao = psicot.ProvRealizacao;
                                        psicotEncontrado.DistRealizacao = psicot.DistRealizacao;
                                        bool respostaPsicot = await _psicotRepository.Editar(psicotEncontrado);
                                        if (respostaPsicot)
                                        {

                                        }
                                    }
                                    else if (psicotEncontrado == null)
                                    {
                                        psicot.Picschave = psicot.Picschave;
                                        var psicotCriado = await _psicotRepository.Criar(psicot);
                                        if (psicotCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Exmes Medicos Auxiliares
                            if (model.ExmeMedicAuxes != null && model.ExmeMedicAuxes.Count > 0)
                            {
                                var exmeMedicAuxList = _mapper.Map<List<ExmeMedicAux>>(model.ExmeMedicAuxes);
                                foreach (var exmeMedicAux in exmeMedicAuxList)
                                {
                                    var exmeMedicAuxEncontrado = await _exmeMedicAuxRepository.Obter(u => u.ExmeMedicAuxchave == exmeMedicAux.ExmeMedicAuxchave);
                                    if (!string.IsNullOrEmpty(exmeMedicAux.ExmeMedicAuxchave) && exmeMedicAuxEncontrado != null)
                                    {
                                        exmeMedicAuxEncontrado.Picschave = exmeMedicAux.Picschave;
                                        exmeMedicAuxEncontrado.Cprm = exmeMedicAux.Cprm;
                                        exmeMedicAuxEncontrado.NomeMedico = exmeMedicAux.NomeMedico;
                                        exmeMedicAuxEncontrado.AcuidOdsemOcu = exmeMedicAux.AcuidOdsemOcu;
                                        exmeMedicAuxEncontrado.AcuidOesemOcu = exmeMedicAux.AcuidOesemOcu;
                                        exmeMedicAuxEncontrado.AcuidAmbSemOcu = exmeMedicAux.AcuidAmbSemOcu;
                                        if (!string.IsNullOrEmpty(exmeMedicAux.SensCromet))
                                        {
                                            exmeMedicAuxEncontrado.SensCromet = exmeMedicAux.SensCromet.Equals("1") ? exmeMedicAux.SensCromet : exmeMedicAux.SensCromet;
                                        }

                                        exmeMedicAuxEncontrado.AcuidOdcomOcu = exmeMedicAux.AcuidOdcomOcu;
                                        exmeMedicAuxEncontrado.AcuidOecomOcu = exmeMedicAux.AcuidOecomOcu;
                                        exmeMedicAuxEncontrado.AcuidAmbComOcu = exmeMedicAux.AcuidAmbComOcu;
                                        if (!string.IsNullOrEmpty(exmeMedicAux.Fonacao))
                                        {
                                            exmeMedicAuxEncontrado.Fonacao = exmeMedicAux.Fonacao.Equals("1") ? exmeMedicAux.Fonacao : exmeMedicAux.Fonacao;
                                        }

                                        exmeMedicAuxEncontrado.Obesidade = exmeMedicAux.Obesidade;
                                        exmeMedicAuxEncontrado.ExamDent = exmeMedicAux.ExamDent;
                                        exmeMedicAuxEncontrado.Desnutricao = exmeMedicAux.Desnutricao;
                                        if (!string.IsNullOrEmpty(exmeMedicAux.AcuiAudt))
                                        {
                                            exmeMedicAuxEncontrado.AcuiAudt = exmeMedicAux.AcuiAudt.Equals("1") ? exmeMedicAux.AcuiAudt : exmeMedicAux.AcuiAudt;
                                        }

                                        exmeMedicAuxEncontrado.PulsoRepouso = exmeMedicAux.PulsoRepouso;
                                        exmeMedicAuxEncontrado.PressRepoMax = exmeMedicAux.PressRepoMax;
                                        exmeMedicAuxEncontrado.PressRepoMin = exmeMedicAux.PressRepoMin;
                                        exmeMedicAuxEncontrado.PressApoEfMax = exmeMedicAux.PressApoEfMax;
                                        exmeMedicAuxEncontrado.PressApoEfMin = exmeMedicAux.PressApoEfMin;
                                        exmeMedicAuxEncontrado.PulsoAposEsfor = exmeMedicAux.PulsoAposEsfor;
                                        exmeMedicAuxEncontrado.Pulso1AposEsforc = exmeMedicAux.Pulso1AposEsforc;
                                        exmeMedicAuxEncontrado.LesoesActuais = exmeMedicAux.LesoesActuais;
                                        exmeMedicAuxEncontrado.CotasMedicasS = exmeMedicAux.CotasMedicasS;
                                        exmeMedicAuxEncontrado.CotasMedicasI = exmeMedicAux.CotasMedicasI;
                                        exmeMedicAuxEncontrado.CotasMedicasV = exmeMedicAux.CotasMedicasV;
                                        exmeMedicAuxEncontrado.CotasMedicasA = exmeMedicAux.CotasMedicasA;
                                        exmeMedicAuxEncontrado.CotasMedicasG = exmeMedicAux.CotasMedicasG;
                                        exmeMedicAuxEncontrado.CotasMedicasE = exmeMedicAux.CotasMedicasE;
                                        exmeMedicAuxEncontrado.ConsultHospital = exmeMedicAux.ConsultHospital;
                                        exmeMedicAuxEncontrado.PormenorizExame = exmeMedicAux.PormenorizExame;
                                        exmeMedicAuxEncontrado.PropostResulMed = exmeMedicAux.PropostResulMed;
                                        exmeMedicAuxEncontrado.PropostAutiliz = exmeMedicAux.PropostAutiliz;
                                        bool respostaExmeMedicAux = await _exmeMedicAuxRepository.Editar(exmeMedicAuxEncontrado);
                                        if (respostaExmeMedicAux)
                                        {

                                        }
                                    }

                                    else if (exmeMedicAuxEncontrado == null)
                                    {
                                        exmeMedicAux.Picschave = exmeMedicAux.Picschave;
                                        var exmeMedicAuxCriado = await _exmeMedicAuxRepository.Criar(exmeMedicAux);
                                        if (exmeMedicAuxCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Orientacao

                            if (model.Orients != null && model.Orients.Count > 0)
                            {
                                var orientModeloList = _mapper.Map<List<Orient>>(model.Orients);
                                foreach (var orient in orientModeloList)
                                {
                                    var orientEncontrado = await _orientRepository.Obter(u => u.Orientchave == orient.Orientchave);
                                    if (!string.IsNullOrEmpty(orient.Orientchave) && orientEncontrado != null)
                                    {
                                        orientEncontrado.Picschave = orient.Picschave;
                                        orientEncontrado.Picschave = orient.Picschave;
                                        orientEncontrado.Cprm = orient.Cprm;
                                        orientEncontrado.CodOfOrient = orient.CodOfOrient;
                                        orientEncontrado.NomeOfOrient = orient.NomeOfOrient;
                                        orientEncontrado.Orientacao = orient.Orientacao;
                                        orientEncontrado.AreaUtiliz = orient.AreaUtiliz;
                                        orientEncontrado.ResultadClassific = orient.ResultadClassific;
                                        orientEncontrado.DataprovComp = orient.DataprovComp;
                                        orientEncontrado.EspcialdadOrient = orient.EspcialdadOrient;
                                        orientEncontrado.UnidadPref = orient.UnidadPref;
                                        orientEncontrado.EspecialdadPrefer = orient.EspecialdadPrefer;
                                        orientEncontrado.TurnoIncorp = orient.TurnoIncorp;
                                        orientEncontrado.RamsForcArmad = orient.RamsForcArmad;
                                        orientEncontrado.ForcEspec = orient.ForcEspec;
                                        orientEncontrado.EspPossEspecialdad = orient.EspPossEspecialdad;
                                        orientEncontrado.EspPossEspecialdadUm = orient.EspPossEspecialdadUm;
                                        orientEncontrado.EspPossEspecialdadDois = orient.EspPossEspecialdadDois;
                                        orientEncontrado.EspPossEscalao = orient.EspPossEscalao;
                                        orientEncontrado.EspPossEscalaoUm = orient.EspPossEscalaoUm;
                                        orientEncontrado.EspPossEscalaoDois = orient.EspPossEscalaoDois;
                                        orientEncontrado.ReEntrevJustContIndc = orient.ReEntrevJustContIndc;
                                        bool respostaOrient = await _orientRepository.Editar(orientEncontrado);
                                        if (respostaOrient)
                                        {

                                        }
                                    }
                                    else if (orientEncontrado == null)
                                    {
                                        orient.Picschave = orient.Picschave;
                                        var psicotCriado = await _orientRepository.Criar(orient);
                                        if (psicotCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion 

                            #region Junta

                            if (model.Junta != null && model.Junta.Count > 0)
                            {
                                var juntaModeloList = _mapper.Map<List<Junta>>(model.Junta);
                                foreach (var junta in juntaModeloList)
                                {
                                    var juntaEncontrado = await _juntaRepository.Obter(u => u.Juntachave == junta.Juntachave);
                                    if (!string.IsNullOrEmpty(junta.Juntachave) && juntaEncontrado != null)
                                    {
                                        juntaEncontrado.Nome = junta.Nome;
                                        juntaEncontrado.Funcao = junta.Funcao;
                                        juntaEncontrado.Picschave = junta.Picschave;
                                        bool respostaJunta = await _juntaRepository.Editar(juntaEncontrado);
                                        if (respostaJunta)
                                        {

                                        }
                                    }
                                    else if (juntaEncontrado == null)
                                    {
                                        junta.Picschave = junta.Picschave;
                                        var juntaCriado = await _juntaRepository.Criar(junta);
                                        if (juntaCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Manclinguas
                            
                            if (model.MancchaveNavigation.Manclinguas != null && model.MancchaveNavigation.Manclinguas.Count > 0)
                            {
                                var manclinguaModeloList = _mapper.Map<List<Manclingua>>(model.MancchaveNavigation.Manclinguas);
                                foreach (var manclingua in manclinguaModeloList)
                                {
                                    var manclinguaEncontrado = await _manclinguaRepository.Obter(u => u.Manclinguastamp == manclingua.Manclinguastamp);
                                    if (!string.IsNullOrEmpty(manclingua.Manclinguastamp) && manclinguaEncontrado != null)
                                    {
                                        manclinguaEncontrado.Lingua = manclingua.Lingua;
                                        manclinguaEncontrado.Fala = manclingua.Fala;
                                        manclinguaEncontrado.Leitura = manclingua.Leitura;
                                        manclinguaEncontrado.Escrita = manclingua.Escrita;
                                        manclinguaEncontrado.Comp = manclingua.Comp;
                                        manclinguaEncontrado.Materna = manclingua.Materna;
                                        manclinguaEncontrado.Mancchave = manclingua.Mancchave;
                                        bool respostaManclingua = await _manclinguaRepository.Editar(manclinguaEncontrado);
                                        if (respostaManclingua)
                                        {

                                        }
                                    }
                                    else if (manclinguaEncontrado == null)
                                    {
                                        manclingua.Mancchave = manclingua.Mancchave;
                                        var manclinguaCriado = await _manclinguaRepository.Criar(manclingua);
                                        if (manclinguaCriado != null)
                                        {

                                        }
                                    }
                                }
                            }

                            #endregion

                            #region Conhecimentos Tecnicos
                            if (model.MancchaveNavigation.ConheTecnicos != null && model.MancchaveNavigation.ConheTecnicos.Count > 0)
                            {
                                var conheTecnicoModeloList = _mapper.Map<List<ConheTecnico>>(model.MancchaveNavigation.ConheTecnicos);
                                foreach (var conheTecnico in conheTecnicoModeloList)
                                {
                                    var conheTecnicoEncontrado = await _conheTecnicoRepository.Obter(u => u.ConheTecnicochave == conheTecnico.ConheTecnicochave);
                                    if (!string.IsNullOrEmpty(conheTecnico.ConheTecnicochave) && conheTecnicoEncontrado != null)
                                    {
                                        conheTecnicoEncontrado.Nome = conheTecnico.Nome;
                                        conheTecnicoEncontrado.Instituicao = conheTecnico.Instituicao;
                                        conheTecnicoEncontrado.Datainicio = conheTecnico.Datainicio;
                                        conheTecnicoEncontrado.Datafim = conheTecnico.Datafim;
                                        conheTecnicoEncontrado.Mancchave = conheTecnico.Mancchave;
                                        bool respostaConheTecnico = await _conheTecnicoRepository.Editar(conheTecnicoEncontrado);
                                        if (respostaConheTecnico)
                                        {

                                        }
                                    }
                                    else if (conheTecnicoEncontrado == null)
                                    {
                                        conheTecnico.Mancchave = conheTecnico.Mancchave;
                                        var manclinguaCriado = await _conheTecnicoRepository.Criar(conheTecnico);
                                        if (manclinguaCriado != null)
                                        {

                                        }
                                    }

                                }
                            }
                            #endregion

                            #region Conhecimento Desportivo
                            if (model.MancchaveNavigation.ConheDesportivos != null && model.MancchaveNavigation.ConheDesportivos.Count > 0)
                            {
                                var conheDesportivoModeloList = _mapper.Map<List<ConheDesportivo>>(model.MancchaveNavigation.ConheDesportivos);
                                foreach (var conheDesportivo in conheDesportivoModeloList)
                                {
                                    var conheDesportivoEncontrado = await _conheDesportivoRepository.Obter(u => u.ConheDesportivochave == conheDesportivo.ConheDesportivochave);
                                    if (!string.IsNullOrEmpty(conheDesportivo.ConheDesportivochave) && conheDesportivoEncontrado != null)
                                    {
                                        conheDesportivoEncontrado.NomeDesporto = conheDesportivo.NomeDesporto;
                                        conheDesportivoEncontrado.Instituicao = conheDesportivo.Instituicao;
                                        conheDesportivoEncontrado.Datainicio = conheDesportivo.Datainicio;
                                        conheDesportivoEncontrado.Datafim = conheDesportivo.Datafim;
                                        conheDesportivoEncontrado.Mancchave = conheDesportivo.Mancchave;
                                        bool respostaConheDesportivo = await _conheDesportivoRepository.Editar(conheDesportivoEncontrado);
                                        if (respostaConheDesportivo)
                                        {

                                        }
                                    }
                                    else if (conheDesportivoEncontrado == null)
                                    {
                                        conheDesportivo.Mancchave = conheDesportivo.Mancchave;
                                        var conheDesportivoCriado = await _conheDesportivoRepository.Criar(conheDesportivo);
                                        if (conheDesportivoCriado != null)
                                        {

                                        }
                                    }
                                }
                            }
                            #endregion

                            dbtransaction.Commit();
                            return resposta;
                        }
                    }
                    catch (Exception ex)
                    {
                        dbtransaction.Rollback();
                        throw new TaskCanceledException("Erro: " + ex.Message);
                    }
                }
                    return true;
            }
            catch (Exception e)
            {
                throw new TaskCanceledException("Erro: " + e.Message);
            }
        }

        private Pic GetModelPicMancebo(PicDto modelo)
        {
            var pic = new Pic();
            pic.Codpics = 0.ToString();
            pic.Picschave = GetPicschave(modelo.Nim);
            pic.Qalterou = modelo.Qalterou;
            pic.Qadatahora = modelo.Qadatahora;
            pic.PassouPcs = true;
            //pic.Cprm = modelo.Cprm;
            //pic.Mancchave = modelo.Mancchave;
            //pic.Nim = modelo.Nim;
            //pic.Nome = modelo.Nome;
            //pic.Centro = true;
            //pic.TipoConvocacao = modelo.TipoConvocacao;
            //pic.Datapres = modelo.Datapres;
            //pic.Prprov = modelo.Prprov;
            //pic.Codprprov = modelo.Codprprov;
            //pic.Prdist = modelo.Prdist;
            //pic.Codprdist = modelo.Codprdist;
            //pic.Prpadm = modelo.Prpadm;
            //pic.Codprpadm = modelo.Codprpadm;
            //pic.Prlocalid = modelo.Prlocalid;
            //pic.Codprlocalid = modelo.Codprlocalid;
            pic.Especialdad = modelo.Especialdad;
            pic.MancchaveNavigation = GetManceboOne(modelo);
            pic.Psicots = GetPsicotecnico(modelo, pic.Picschave);
            pic.ExmeMedicAuxes = GetExmeMedicAuxilizr(modelo, pic.Picschave);
            pic.Orients = GetOrientacao(modelo, pic.Picschave);
            pic.Junta = GetChefeJunta(modelo,pic.Picschave);
            pic.MancchaveNavigation.Manclinguas = GetManclingua(modelo);
            pic.MancchaveNavigation.ConheTecnicos = GetConheTecnico(modelo);
            pic.MancchaveNavigation.ConheDesportivos = GetConheDesportivos(modelo);
            return pic;
        }



        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var manceboEncontrado = await _picRepository.Obter(u =>
                    u.Picschave == id);
                if (manceboEncontrado == null)
                {
                    throw new TaskCanceledException("Pcs nao existe");
                }

                bool resposta = await _picRepository.Eliminar(manceboEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar pcs");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public Mancebo GetManceboOne(PicDto pic)
        {
            var mancebo = new Mancebo();
            mancebo.Mancchave = pic.Mancchave;
            mancebo.Morada = pic.Morada;
            //mancebo.Datanasc = Convert.ToDateTime(GetManc(pic.Mancchave).Rows[0]["datanasc"]);
            mancebo.Nim = Convert.ToInt64(GetManc(pic.Mancchave).Rows[0]["nim"]);
            mancebo.Mprov = _provService.GetProvByChave(pic.Mprovchave).Descricao;
            mancebo.Codmprov = _provService.GetProvByChave(pic.Mprovchave).Codprov;
            mancebo.Mdist = _distritoService.GetDistByChave(pic.Mdistchave).Descricao;
            mancebo.Codmdist = _distritoService.GetDistByChave(pic.Mdistchave).Coddist;
            mancebo.Mpadm = _padService.GetPadByChave(pic.Mpadchave).Pad;
            mancebo.Codmpadm = _padService.GetPadByChave(pic.Mpadchave).Codpad;
            mancebo.Morquart = pic.Morquart;
            mancebo.Morncasa = pic.Morncasa;
            mancebo.Nacional = pic.Nacional;
            mancebo.Altura = pic.Altura;
            mancebo.Estcivil = pic.Estcivil;
            mancebo.Filhos = pic.Filhos; 
            mancebo.Calcado = pic.Calcado;
            mancebo.Telef = pic.Telef;
            mancebo.Telef2 = pic.Telef2;
            mancebo.Email = pic.Email;
            mancebo.Nuit = pic.Nuit;
            mancebo.Cprm = pic.Cprm;
            mancebo.Peso = pic.Peso;
            mancebo.Qalterou = pic.Qalterou;
            mancebo.Qadatahora = pic.Qadatahora;
            
            if (pic.Orient!.Count>0)
            {
                if (!string.IsNullOrEmpty(pic.Orient[0].ResultadClassific))
                {
                    if (pic.Orient[0].ResultadClassific.Equals("T"))
                    {
                        mancebo.Situacao = "Pronto a Incorporar".Trim();
                    }
                    if (pic.Orient[0].ResultadClassific.Equals("I"))
                    {
                        mancebo.Situacao = "Inapto".Trim();
                    }
                    if (pic.Orient[0].ResultadClassific.Equals("AC"))
                    {
                        mancebo.Situacao = "Aguarda Classificação".Trim();
                    }
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].ResultClassificachave))
                {
                    pic.Orient[0].ResultadClassific= _auxiliarService.GetAuxiliarDescByChave(pic.Orient[0].ResultClassificachave).Result;

                    if (pic.Orient[0].ResultadClassific.Equals("T"))
                    {
                        mancebo.Situacao = "Pronto a Incorporar".Trim();
                    }
                    if (pic.Orient[0].ResultadClassific.Equals("I"))
                    {
                        mancebo.Situacao = "Inapto".Trim();
                    }
                    if (pic.Orient[0].ResultadClassific.Equals("AC"))
                    {
                        mancebo.Situacao = "Aguarda Classificação".Trim();
                    }
                }

                
            }

            return mancebo;
        }

        

        private List<Psicot> GetPsicotecnico(PicDto pic,string picschave)
        {
            var psicot = new Psicot();
            var psicotList = new List<Psicot>();
            if (pic.Psicot!.Count>0)
            {
                psicot.Psicotchave = string.IsNullOrEmpty(pic.Psicot[0].Psicotchave) ? Pbl.Stamp() : pic.Psicot[0].Psicotchave;
                psicot.Picschave = picschave;
                psicot.Codpsic = 0.ToString();
                if (!string.IsNullOrEmpty(pic.Psicot[0].Cprm))
                {
                    psicot.Cprm = pic.Psicot[0].Cprm;
                }
                else if (!string.IsNullOrEmpty(pic.Psicot[0].ProvPsicotecnicochave))
                {
                    psicot.Cprm = _provService.GetProvByChave(pic.Psicot[0].ProvPsicotecnicochave).Descricao;
                }

                if (!string.IsNullOrEmpty(pic.Psicot[0].NomeControlador))
                {
                    psicot.NomeControlador = pic.Psicot[0].NomeControlador;
                }
                else if (!string.IsNullOrEmpty(pic.Psicot[0].Psicotecnicochave))
                {
                    psicot.NomeControlador = _recenService.GetRecenByChave(pic.Psicot[0].Psicotecnicochave).Result;
                }

                
                psicot.Sinc = pic.Psicot[0].Sinc;
                psicot.Prenpsic = pic.Psicot[0].Prenpsic;
                psicot.Aritm = pic.Psicot[0].Aritm;
                psicot.Dit = pic.Psicot[0].Dit;
                psicot.Calig = pic.Psicot[0].Calig;
                psicot.DataReal = Convert.ToDateTime(pic.Psicot[0].DataReal);
                
                if (!string.IsNullOrEmpty(pic.Psicot[0].ProvRealizacao))
                {
                    psicot.ProvRealizacao = pic.Psicot[0].ProvRealizacao;
                }
                else if (!string.IsNullOrEmpty(pic.Psicot[0].ProvRealizachave))
                {
                    psicot.ProvRealizacao = _provService.GetProvByChave(pic.Psicot[0].ProvRealizachave).Descricao;
                }

                if (!string.IsNullOrEmpty(pic.Psicot[0].DistRealizacao))
                {
                    psicot.DistRealizacao = pic.Psicot[0].DistRealizacao;
                }
                else if (!string.IsNullOrEmpty(pic.Psicot[0].DistRealizachave))
                {
                    psicot.DistRealizacao = _distritoService.GetDistByChave(pic.Psicot[0].DistRealizachave).Descricao;
                }
                
                psicotList.Add(psicot);
                return psicotList;
            }
            else
            {
                return psicotList;
            }

        }

        private List<ExmeMedicAux> GetExmeMedicAuxilizr(PicDto pic,string picschave)
        {
            var exmeMedicAuxList=new List<ExmeMedicAux>();
            var exmeMedicAux = new ExmeMedicAux();
            if (pic.ExmeMedicAux!.Count > 0)
            {
                exmeMedicAux.ExmeMedicAuxchave = string.IsNullOrEmpty(pic.ExmeMedicAux[0].ExmeMedicAuxchave) ? Pbl.Stamp() : pic.ExmeMedicAux[0].ExmeMedicAuxchave;
                exmeMedicAux.Picschave = picschave;
                
                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].Cprm))
                {
                    exmeMedicAux.Cprm = pic.ExmeMedicAux[0].Cprm;
                }
                else if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].ProvExmeMedicAuxchave))
                {
                    exmeMedicAux.Cprm = _provService.GetProvByChave(pic.ExmeMedicAux[0].ProvExmeMedicAuxchave).Descricao;
                }

                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].NomeMedico))
                {
                    exmeMedicAux.NomeMedico = pic.ExmeMedicAux[0].NomeMedico;
                }
                else if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].Medicochave))
                {
                    exmeMedicAux.NomeMedico = _recenService.GetRecenByChave(pic.ExmeMedicAux[0].Medicochave).Result;
                }
                
                exmeMedicAux.AcuidOdsemOcu = pic.ExmeMedicAux[0].AcuidOdsemOcu;
                exmeMedicAux.AcuidOesemOcu = pic.ExmeMedicAux[0].AcuidOesemOcu;
                exmeMedicAux.AcuidAmbSemOcu = pic.ExmeMedicAux[0].AcuidAmbSemOcu;
                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].SensCromet))
                {
                    exmeMedicAux.SensCromet = pic.ExmeMedicAux[0].SensCromet.Equals("1") ? "S" : pic.ExmeMedicAux[0].SensCromet;
                }

                exmeMedicAux.AcuidOdcomOcu = pic.ExmeMedicAux[0].AcuidOdcomOcu;
                exmeMedicAux.AcuidOecomOcu = pic.ExmeMedicAux[0].AcuidOecomOcu;
                exmeMedicAux.AcuidAmbComOcu = pic.ExmeMedicAux[0].AcuidAmbComOcu;

                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].Fonacao))
                {
                    exmeMedicAux.Fonacao = pic.ExmeMedicAux[0].Fonacao.Equals("1") ? "S" : pic.ExmeMedicAux[0].Fonacao;
                }
                
                
                exmeMedicAux.Obesidade = pic.ExmeMedicAux[0].Obesidade;
                exmeMedicAux.ExamDent = pic.ExmeMedicAux[0].ExamDent;
                exmeMedicAux.Desnutricao = pic.ExmeMedicAux[0].Desnutricao;
                if (!string.IsNullOrEmpty(pic.ExmeMedicAux[0].AcuiAudt))
                {
                    exmeMedicAux.AcuiAudt = pic.ExmeMedicAux[0].AcuiAudt.Equals("1") ? "S" : pic.ExmeMedicAux[0].AcuiAudt;
                }
                
                exmeMedicAux.PulsoRepouso = pic.ExmeMedicAux[0].PulsoRepouso;
                exmeMedicAux.PressRepoMax = pic.ExmeMedicAux[0].PressRepoMax;
                exmeMedicAux.PressRepoMin = pic.ExmeMedicAux[0].PressRepoMin;
                exmeMedicAux.PressApoEfMax = pic.ExmeMedicAux[0].PressApoEfMax;
                exmeMedicAux.PressApoEfMin = pic.ExmeMedicAux[0].PressApoEfMin;
                exmeMedicAux.PulsoAposEsfor = pic.ExmeMedicAux[0].PulsoAposEsfor;
                exmeMedicAux.Pulso1AposEsforc = pic.ExmeMedicAux[0].Pulso1AposEsforc;
                exmeMedicAux.LesoesActuais = pic.ExmeMedicAux[0].LesoesActuais;
                exmeMedicAux.CotasMedicasS = pic.ExmeMedicAux[0].CotasMedicasS;
                exmeMedicAux.CotasMedicasI = pic.ExmeMedicAux[0].CotasMedicasI;
                exmeMedicAux.CotasMedicasV = pic.ExmeMedicAux[0].CotasMedicasV;
                exmeMedicAux.CotasMedicasA = pic.ExmeMedicAux[0].CotasMedicasA;
                exmeMedicAux.CotasMedicasG = pic.ExmeMedicAux[0].CotasMedicasG;
                exmeMedicAux.CotasMedicasE = pic.ExmeMedicAux[0].CotasMedicasE;
                exmeMedicAux.ConsultHospital = pic.ExmeMedicAux[0].ConsultHospital;
                exmeMedicAux.PormenorizExame = pic.ExmeMedicAux[0].PormenorizExame;
                exmeMedicAux.PropostResulMed = pic.ExmeMedicAux[0].PropostResulMed;
                exmeMedicAux.PropostAutiliz = pic.ExmeMedicAux[0].PropostAutiliz;
                exmeMedicAuxList.Add(exmeMedicAux);
                return exmeMedicAuxList;
            }
            else
            {
                return exmeMedicAuxList;
            }
        }

        private List<Orient> GetOrientacao(PicDto pic,string picschave)
        {
            var orientList = new List<Orient>();
            var orient = new Orient();
            if (pic.Orient!.Count > 0)
            {
                orient.Orientchave = string.IsNullOrEmpty(pic.Orient[0].Orientchave) ? Pbl.Stamp() : pic.Orient[0].Orientchave;
                orient.Picschave = picschave;
                if (!string.IsNullOrEmpty(pic.Orient[0].Cprm))
                {
                    orient.Cprm = pic.Orient[0].Cprm;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].ProvOrientchave))
                {
                    orient.Cprm = _provService.GetProvByChave(pic.Orient[0].ProvOrientchave).Descricao;
                }
                
                orient.CodOfOrient = pic.Orient[0].CodOfOrient;
                if (!string.IsNullOrEmpty(pic.Orient[0].NomeOfOrient))
                {
                    orient.NomeOfOrient = pic.Orient[0].NomeOfOrient;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].Orientadorchave))
                {
                    orient.NomeOfOrient = _recenService.GetRecenByChave(pic.Orient[0].Orientadorchave).Result;
                }
                else
                {
                    orient.NomeOfOrient = "";
                }

                orient.Orientacao = pic.Orient[0].Orientacao;
                if (!string.IsNullOrEmpty(pic.Orient[0].AreaUtiliz))
                {
                    orient.AreaUtiliz = pic.Orient[0].AreaUtiliz;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].AreaUtilizacaochave))
                {
                    orient.AreaUtiliz = _auxiliarService.GetAuxiliarDescByChave(pic.Orient[0].AreaUtilizacaochave).Result;
                }

                if (!string.IsNullOrEmpty(pic.Orient[0].ResultadClassific))
                {
                    orient.ResultadClassific = pic.Orient[0].ResultadClassific;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].ResultClassificachave))
                {
                    pic.Orient[0].ResultadClassific = _auxiliarService.GetAuxiliarDescByChave(pic.Orient[0].ResultClassificachave).Result;
                }

                
                orient.DataprovComp = Convert.ToDateTime(pic.Orient[0].DataprovComp);
                orient.EspcialdadOrient = pic.Orient[0].EspcialdadOrient;
                if (!string.IsNullOrEmpty(pic.Orient[0].UnidadPref))
                {
                    orient.UnidadPref = pic.Orient[0].UnidadPref;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].UnidadePreferchave))
                {
                    orient.UnidadPref = _unidadeService.GetUnidadeByChave(pic.Orient[0].UnidadePreferchave).Descricao;
                }
                
                if (!string.IsNullOrEmpty(pic.Orient[0].EspecialdadPrefer))
                {
                    orient.EspecialdadPrefer = pic.Orient[0].EspecialdadPrefer;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].EspecialidadePreferchave))
                {
                    orient.EspecialdadPrefer = _sitService.GetSitByChave(pic.Orient[0].EspecialidadePreferchave).Descricao;
                }

                if (!string.IsNullOrEmpty(pic.Orient[0].TurnoIncorp))
                {
                    orient.TurnoIncorp = pic.Orient[0].TurnoIncorp;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].TurnoIncorporachave))
                {
                    orient.TurnoIncorp = _auxiliarService.GetAuxiliarDescByChave(pic.Orient[0].TurnoIncorporachave).Result;
                }
                
                if (!string.IsNullOrEmpty(pic.Orient[0].RamsForcArmad))
                {
                    orient.RamsForcArmad = pic.Orient[0].RamsForcArmad;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].RamoForcaArmadachave))
                {
                    orient.RamsForcArmad = _unidadeService.GetUnidadeByChave(pic.Orient[0].RamoForcaArmadachave).Descricao;
                }

                if (!string.IsNullOrEmpty(pic.Orient[0].ForcEspec))
                {
                    orient.ForcEspec = pic.Orient[0].ForcEspec;
                }
                else if (!string.IsNullOrEmpty(pic.Orient[0].ForcaEspeciaischave))
                {
                    orient.ForcEspec = _sitService.GetSitByChave(pic.Orient[0].ForcaEspeciaischave).Descricao;
                }
                orient.EspPossEspecialdad = pic.Orient[0].EspPossEspecialdad;
                orient.EspPossEspecialdadUm = pic.Orient[0].EspPossEspecialdadUm;
                orient.EspPossEspecialdadDois = pic.Orient[0].EspPossEspecialdadDois;
                orient.EspPossEscalao = pic.Orient[0].EspPossEscalao;
                orient.EspPossEscalaoUm = pic.Orient[0].EspPossEscalaoUm;
                orient.EspPossEscalaoDois = pic.Orient[0].EspPossEscalaoDois;
                orient.ReEntrevJustContIndc = pic.Orient[0].ReEntrevJustContIndc;
                orientList.Add(orient);
                return orientList;
            }
            else
            {
                return orientList;
            }
        }

        private List<Junta> GetChefeJunta(PicDto pic,string picschave)
        {
            var juntalist = new List<Junta>();
            var junta = new Junta();
            if (pic.Junta!.Count > 0)
            {
                junta.Juntachave = string.IsNullOrEmpty(pic.Junta[0].Juntachave) ? Pbl.Stamp() : pic.Junta[0].Juntachave;
                
                if (!string.IsNullOrEmpty(pic.Junta[0].Nome))
                {
                    junta.Nome = pic.Junta[0].Nome;
                }
                else if (!string.IsNullOrEmpty(pic.Junta[0].PresidJuntahave))
                {
                    junta.Nome = _recenService.GetRecenByChave(pic.Junta[0].PresidJuntahave).Result;
                }

                if (!string.IsNullOrEmpty(pic.Junta[0].Funcao))
                {
                    junta.Funcao = pic.Junta[0].Funcao;
                }
                else if (!string.IsNullOrEmpty(pic.Junta[0].Funcaochave))
                {
                    junta.Funcao = _sitService.GetSitByChave(pic.Junta[0].Funcaochave).Descricao;
                }
                
                junta.Picschave = picschave;
                juntalist.Add(junta);
                return juntalist;
            }
            else
            {
                return juntalist;
            }
           
        }

        private List<Manclingua> GetManclingua(PicDto pic)
        {
            var manclingualist = new List<Manclingua>();


            if (pic.Manclingua != null)
            {
                foreach (var mancling in pic.Manclingua)
                {
                    var manclingua = new Manclingua();
                    if (!string.IsNullOrEmpty(mancling.Lingua) && !string.IsNullOrEmpty(mancling.Fala))
                    {
                        manclingua.Manclinguastamp = string.IsNullOrEmpty(mancling.Manclinguastamp)
                            ? Pbl.Stamp()
                            : mancling.Manclinguastamp;
                        manclingua.Lingua = _sitService.GetSitByChave(mancling.Linguachave).Descricao;
                        manclingua.Fala = _sitService.GetSitByChave(mancling.Falachave).Descricao;
                        manclingua.Leitura = _sitService.GetSitByChave(mancling.Leiturachave).Descricao;
                        manclingua.Escrita = _sitService.GetSitByChave(mancling.Escritachave).Descricao;
                        manclingua.Comp = _sitService.GetSitByChave(mancling.Compchave).Descricao;
                        manclingua.Materna = mancling.Materna;
                        manclingua.Mancchave = pic.Mancchave;
                        manclingualist.Add(manclingua);
                    }
                    else if (string.IsNullOrEmpty(mancling.Lingua)  && !string.IsNullOrEmpty(mancling.Linguachave))
                    {
                        manclingua.Manclinguastamp = Pbl.Stamp();
                        manclingua.Lingua = _sitService.GetSitByChave(mancling.Linguachave).Descricao;
                        manclingua.Fala = _sitService.GetSitByChave(mancling.Falachave).Descricao;
                        manclingua.Leitura = _sitService.GetSitByChave(mancling.Leiturachave).Descricao;
                        manclingua.Escrita = _sitService.GetSitByChave(mancling.Escritachave).Descricao;
                        manclingua.Comp = _sitService.GetSitByChave(mancling.Compchave).Descricao;
                        manclingua.Materna = mancling.Materna;
                        manclingua.Mancchave = pic.Mancchave;
                        manclingualist.Add(manclingua);
                    }
                }
                
            }

            return manclingualist;

        }

        private List<ConheTecnico> GetConheTecnico(PicDto pic)
        {
            var conheTecnicoList = new List<ConheTecnico>();


            if (pic.ConheTecnico != null)
            {
                foreach (var tecnico in pic.ConheTecnico)
                {
                    if (!string.IsNullOrEmpty(tecnico.Nome) && !string.IsNullOrEmpty(tecnico.Instituicao))
                    {
                        var conheTecnico = new ConheTecnico();
                        conheTecnico.ConheTecnicochave = string.IsNullOrEmpty(tecnico.ConheTecnicochave) ? Pbl.Stamp() : tecnico.ConheTecnicochave;
                        if (!string.IsNullOrEmpty(tecnico.Nome))
                        {
                            conheTecnico.Nome = tecnico.Nome;
                        }
                        else if (!string.IsNullOrEmpty(tecnico.ConheTecchave))
                        {
                            conheTecnico.Nome = _sitService.GetSitByChave(tecnico.ConheTecchave).Descricao;
                        }

                        conheTecnico.Instituicao = tecnico.Instituicao;
                        conheTecnico.Datainicio = Convert.ToDateTime(tecnico.Datainicio);
                        conheTecnico.Datafim = tecnico.Datafim;
                        conheTecnico.Mancchave = pic.Mancchave;
                        conheTecnicoList.Add(conheTecnico);
                    }
                        
                }
            }

            return conheTecnicoList;
           

        }

        private List<ConheDesportivo> GetConheDesportivos(PicDto pic)
        {
            var conheDesportivoList = new List<ConheDesportivo>();

            if (pic.ConheDesportivo != null)
            {
                foreach (var desportivo in pic.ConheDesportivo)
                {
                    var conheDesportivo = new ConheDesportivo();
                    if (!string.IsNullOrEmpty(desportivo.NomeDesporto) && !string.IsNullOrEmpty(desportivo.Instituicao))
                    {
                        conheDesportivo.ConheDesportivochave = string.IsNullOrEmpty(desportivo.ConheDesportivochave) ? Pbl.Stamp() : desportivo.ConheDesportivochave;

                        if (!string.IsNullOrEmpty(desportivo.NomeDesporto))
                        {
                            conheDesportivo.NomeDesporto = desportivo.NomeDesporto;
                        }
                        else if (!string.IsNullOrEmpty(desportivo.ConheDesportchave))
                        {
                            conheDesportivo.NomeDesporto = _sitService.GetSitByChave(desportivo.ConheDesportchave).Descricao;
                        }

                        conheDesportivo.Instituicao = desportivo.Instituicao;
                        conheDesportivo.Datainicio = Convert.ToDateTime(desportivo.Datainicio);
                        conheDesportivo.Datafim = desportivo.Datafim;
                        conheDesportivo.Mancchave = pic.Mancchave;
                        conheDesportivoList.Add(conheDesportivo);
                        return conheDesportivoList;
                    }
                }
            }

            return conheDesportivoList;
        }

        private DataTable GetManc(string mancchave)
        {
            var qry = $"select * from mancebo where mancchave='{mancchave.Trim()}'";
            var manceboDt = _picRepository.GetDataTable(qry).Result;
           return manceboDt;
        }


        public bool CheckIntOrString(string parametro)
        {
            long nimNome;
            if (long.TryParse(parametro, out nimNome))
            {
                return true;
            }
            else
            {
                return false;
            }

        }


    }
}

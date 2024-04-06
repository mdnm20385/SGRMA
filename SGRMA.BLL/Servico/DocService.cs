using System;
using System.Collections.Generic;
using System.Data;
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
    public class DocService:IDocService
    {
        private readonly IGenericRepository<Doc> _docRepository;
        private readonly IMapper _mapper;

        public DocService(IGenericRepository<Doc> docRepository, IMapper mapper)
        {
            _docRepository = docRepository;
            _mapper = mapper;
        }
        public async Task<List<DocDto>> Lista()
        {
            try
            {
                var qry = $"select * from docs";
                var docDt = _docRepository.GetDataTable(qry).Result;
                List<DocDto> docList = new List<DocDto>();
                foreach (DataRow item in docDt.Rows)
                {
                    DocDto docDto = new DocDto();
                    docDto.Codigo = Convert.ToDecimal(item["codigo"]);
                    docDto.Docchave = item["docchave"].ToString()!.Trim();
                    docDto.Descricao = item["descricao"].ToString()!.Trim();
                    docList.Add(docDto);
                }

                return docList;
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<DocDto>> Lista(string descricao)
        {
            try
            {

                var qry = string.Empty;
                if (!string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from docs where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%'
                            order by codigo";
                }
                else if (string.IsNullOrEmpty(descricao))
                {
                    qry = $@"select * from docs
                            order by codigo";
                }

                //var docDto = await _docRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationDocDto(docDto);
                var docDt = await _docRepository.GetDataTable(qry);
                var result = await GetDocDt(docDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<DocDto>> GetDocDt(DataTable docDt)
        {
            var docList=new List<DocDto>();
            foreach (var dr in docDt.AsEnumerable())
            {
                var doc=GetDocDr(dr);
                docList.Add(doc);
            }
            return docList;
        }

        private DocDto GetDocDr(DataRow dr)
        {
            var doc = new DocDto();
            doc.Codigo = !string.IsNullOrEmpty(dr["codigo"].ToString()) ? Convert.ToInt32(dr["codigo"]) : 0;
            doc.Descricao = dr["descricao"].ToString()!.Trim();
            doc.Docchave = dr["docchave"].ToString()!.Trim();
            doc.Bi = Convert.ToBoolean(dr["bi"]);
            return doc;
        }

        private async Task<PaginationResponse<List<DocDto>>> ConvertToPaginationDocDto(DAL.Repository.PaginationResponse<List<Doc>> doc)
        {
            var data = GetConvertToDocDto(doc.Data);

            var result = new PaginationResponse<List<DocDto>>(doc.TotalCount, data, doc.CurrentPageNumber, doc.PageSize);

            return result;
        }
        
        private List<DocDto> GetConvertToDocDto(List<Doc> docData)
        {
            var listDoc = new List<DocDto>();

            foreach (var doc in docData)
            {
                var docDto = GetDoc(doc);
                listDoc.Add(docDto);
            }
            return listDoc;
        }

        private DocDto GetDoc(Doc docs)
        {
            var doc = new DocDto();
            doc.Codigo = docs.Codigo;
            doc.Descricao = docs.Descricao;
            doc.Docchave = docs.Docchave;
            doc.Bi = docs.Bi;
            return doc;
        }

        public async Task<DocDto> Criar(DocDto modelo)
        {
            try
            {
                modelo.Docchave = Pbl.Stamp().Trim();
                var docCriado = await _docRepository.Criar(_mapper.Map<Doc>(modelo));
                if (string.IsNullOrEmpty(docCriado.Docchave))
                {
                    throw new TaskCanceledException("Não foi possivel criar documento");
                }

                var query = await _docRepository.Consultar(u => u.Docchave == docCriado.Docchave);
                docCriado = query.First();

                return _mapper.Map<DocDto>(docCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(DocDto modelo)
        {
            try
            {
                var docModelo = _mapper.Map<Doc>(modelo);
                var docEncontrado = await _docRepository.Obter(u => u.Docchave == modelo.Docchave);
                if (docEncontrado == null)
                {
                    throw new TaskCanceledException("Documento não existe");
                }
                #region Passarem de Parametro

                docEncontrado.Codigo = docModelo.Codigo;
                docEncontrado.Descricao = docModelo.Descricao;
                docEncontrado.Bi = docModelo.Bi;
        #endregion

        bool resposta = await _docRepository.Editar(docEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar documento");
                return resposta;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var docEncontrado = await _docRepository.Obter(u =>
                    u.Docchave == id.Trim());
                if (docEncontrado == null)
                {
                    throw new TaskCanceledException("Documento nao existe");
                }

                bool resposta = await _docRepository.Eliminar(docEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar documento");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int coddocs = await _docRepository.Maxiomo("docs", "codigo", "");
            return coddocs;
        }
        
        public DocDto GetDoc(string recenDocumento)
        {
            var docDto = new DocDto();
            if (!string.IsNullOrEmpty(recenDocumento))
            {
                var qry = $"select * from docs where lTrim(rTrim(descricao))='{recenDocumento.Trim()}'";
                var docDt = _docRepository.GetDataTable(qry).Result;
                docDto.Codigo = Convert.ToDecimal(docDt.Rows[0]["codigo"]);
                docDto.Docchave = docDt.Rows[0]["docchave"].ToString()!.Trim();
                docDto.Descricao = docDt.Rows[0]["descricao"].ToString()!.Trim();
                return docDto;
            }
            else
            {
                return docDto;
            }
        }

        public async Task<string> GetDocumentoDesc(string doc)
        {
            try
            {
                if (!string.IsNullOrEmpty(doc))
                {
                    if (doc.Trim()== "Cédula Pessoal".Trim())
                    {
                        doc = "Cedula Pessoal";
                    }
                    if (doc.Trim() == "Número do Talão".Trim())
                    {
                        doc = "Talão";
                    }
                    var qry = $"select * from docs where lTrim(rTrim(descricao)) ='{doc.Trim()}'";
                    var dt = await _docRepository.GetDataTable(qry);
                    if (dt.Rows.Count>0)
                    {
                        var result = dt.Rows[0]["docchave"].ToString()!.Trim();
                        return result;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }

        }

        public DocDto GetDocByDocchave(string docchave)
        {
            var doc = new DocDto();
            if (!string.IsNullOrEmpty(docchave))
            {

                var qry = $"select * from docs where lTrim(rTrim(docchave))='{docchave.Trim()}'";
                var docDt = _docRepository.GetDataTable(qry).Result;
                doc.Codigo = Convert.ToDecimal(docDt.Rows[0]["codigo"]);
                doc.Docchave = docDt.Rows[0]["docchave"].ToString()!.Trim();
                doc.Descricao = docDt.Rows[0]["descricao"].ToString()!.Trim();
                doc.Bi = Convert.ToBoolean(docDt.Rows[0]["bi"]);
                return doc;
            }
            else
            {
                return doc;
            }
        }
    }
}

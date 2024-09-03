using System;
using System.Collections.Generic;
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
                var docDt = _docRepository.GetObjectList(qry).Result;
                var docList = _mapper.Map<List<Doc>, List<DocDto>>(docDt);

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
                qry = !string.IsNullOrEmpty(descricao) ? $@"select * from docs where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%'
                            order by codigo" : $@"select * from docs
                            order by codigo";
                
                var docDt = await _docRepository.GetObjectList(qry);
                var result = _mapper.Map<List<Doc>, List<DocDto>>(docDt);
                return  result;
            }
            catch
            {
                throw;
            }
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
            if (!string.IsNullOrEmpty(recenDocumento))
            {
                var qry = $"select * from docs where lTrim(rTrim(descricao))='{recenDocumento.Trim()}'";
                var docDt = _docRepository.GetObject(qry).Result;
                var docDto = _mapper.Map<Doc, DocDto>(docDt);
                return docDto;
            }
            else
            {
                return null;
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
                    var dt = await _docRepository.GetObject(qry);
                    if (dt!=null)
                    {
                        var result = dt.Docchave!.Trim();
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
            if (!string.IsNullOrEmpty(docchave))
            {

                var qry = $"select * from docs where lTrim(rTrim(docchave))='{docchave.Trim()}'";
                var docDt = _docRepository.GetObject(qry).Result;
                var doc = _mapper.Map<Doc, DocDto>(docDt);
                return doc;
            }
            else
            {
                return null;
            }
        }
    }
}

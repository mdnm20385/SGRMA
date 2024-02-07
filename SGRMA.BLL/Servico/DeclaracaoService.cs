using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class DeclaracaoService : IDeclaracaoService
    {
        private readonly IGenericRepository<Declaracao> _declaracaoRepository;
        private readonly IMapper _mapper;

        public DeclaracaoService(IGenericRepository<Declaracao> declaracaoRepository, IMapper mapper)
        {
            _declaracaoRepository = declaracaoRepository;
            _mapper = mapper;
        }
        
        public async Task<List<DeclaracaoDto>> Lista()
        {
            try
            {
                var listaDeclaracao = await _declaracaoRepository.Consultar();
                return _mapper.Map<List<DeclaracaoDto>>(listaDeclaracao.ToList());
            }
            catch
            {
                throw;
            }
        }
    }
}

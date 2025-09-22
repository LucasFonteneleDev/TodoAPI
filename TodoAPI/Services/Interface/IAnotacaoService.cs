using TodoAPI.DTO;
using TodoAPI.Entity;
using TodoAPI.Services.Implementation;

namespace TodoAPI.Services.Interface
{
    public interface IAnotacaoService
    {
        public Task<int> VerificarDuplicidadeTitulo(string titulo);

        public Task<int> CreateAsync(AnotacaoDTO anotacao);

        public Task<int> UpdateAsync(AnotacaoDTO anotacao, int id);

        public Task<bool> DeleteAsync(int id);

        public Task<List<int>> DeleteRange(List<int> ids);

        public Task<Anotacao> GetById(int id);

        public Task<List<Anotacao>> GetAnotacoesAsync();
    }
}

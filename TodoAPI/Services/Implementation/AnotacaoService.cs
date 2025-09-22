using Microsoft.EntityFrameworkCore;
using Npgsql.Replication;
using TodoAPI.Database;
using TodoAPI.DTO;
using TodoAPI.Entity;
using TodoAPI.Services.Interface;

namespace TodoAPI.Services.Implementation
{
    public class AnotacaoService : IAnotacaoService
    {
        private TodoDbContext dbcontext;
        public AnotacaoService(TodoDbContext _dbcontext)
        {
            dbcontext = _dbcontext;
        }

        public async Task<int> VerificarDuplicidadeTitulo(string titulo)
        {
            return await dbcontext.Anotacao.Where(x=> titulo == x.Titulo).CountAsync();
        }

        public async Task<int> CreateAsync(AnotacaoDTO anotacao)
        {
            var repetidos = await VerificarDuplicidadeTitulo(anotacao.Titulo);

            if (repetidos > 0)
            {
                if(repetidos == 1)
                    throw new Exception($"Já existem uma anotação com o mesmo título");
                else
                    throw new Exception($"Já existem {repetidos} anotações com o mesmo título");
            }

            var nova_anotacao = new Anotacao
            {
                Titulo = anotacao.Titulo,
                Texto = anotacao.Texto,

                data_cadastro = DateTime.Now,
            };

            dbcontext.Add(nova_anotacao);
            await dbcontext.SaveChangesAsync();

            return nova_anotacao.Id;
        }

        public async Task<int> UpdateAsync(AnotacaoDTO anotacaoDTO, int id)
        {
            var anotacao = await GetById(id);

            anotacao.data_update = DateTime.Now;
            anotacao.Titulo = anotacaoDTO.Titulo;
            anotacao.Texto = anotacaoDTO.Texto;

            await dbcontext.SaveChangesAsync();

            return anotacao.Id;
        }

        public async Task<Anotacao> GetById(int id)
        {
            var anotacao = await dbcontext.Anotacao.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (anotacao == null)
                throw new Exception("Nenhum anotação encontrada com esta ID");

            return anotacao;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var anotacao = await GetById(id);

            dbcontext.Anotacao.Remove(anotacao);

            await dbcontext.SaveChangesAsync();

            return true;
        }

        //todo: melhorar eficiencia do códig0
        public async Task<List<int>> DeleteRange(List<int> ids)
        {
            var anotacoes = await dbcontext.Anotacao.Where(x => ids.Contains(x.Id)).ToListAsync();
            var _ids = anotacoes.Select(x=>x.Id).ToList();

            dbcontext.RemoveRange(anotacoes);
            await dbcontext.SaveChangesAsync();

            return _ids;
        }

        public async Task<List<Anotacao>> GetAnotacoesAsync()
        {
            return await dbcontext.Anotacao.ToListAsync();
        }
    }
}

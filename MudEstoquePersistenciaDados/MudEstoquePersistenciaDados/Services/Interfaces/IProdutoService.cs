using MudEstoquePersistenciaDados.Models;

namespace MudEstoquePersistenciaDados.Services.Interfaces
{
    public interface IProdutoService
    {
        Task<IEnumerable<Produto>> ListarTodosAsync();

        Task<Produto?> ObterPorIdAsync(int id);

        Task<int> AdicionarAsync(Produto produto);

        Task<bool> AlterarAsync(Produto produto);

        Task<bool> ExcluirAsync(int id);
    }
}

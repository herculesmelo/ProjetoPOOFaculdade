using MudEstoquePersistenciaDados.Models;

namespace MudEstoquePersistenciaDados.Services.Interfaces
{
    public interface IFornecedorService
    {
        Task<IEnumerable<Fornecedor>> ListarTodosAsync();

        Task<Fornecedor?> ObterPorIdAsync(int id);

        Task<int> AdicionarAsync(Fornecedor fornecedor);

        Task<bool> AlterarAsync(Fornecedor  fornecedor);

        Task<bool> ExcluirAsync(int id);
    }
}

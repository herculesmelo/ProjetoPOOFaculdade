using MudEstoquePersistenciaDados.Models;

namespace MudEstoquePersistenciaDados.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<Categoria>> ListarTodosAsync();

        Task<Categoria?> ObterPorIdAsync(int id);

        Task<int> AdicionarAsync(Categoria categoria);

        Task<bool> AlterarAsync(Categoria categoria);

        Task<bool> ExcluirAsync(int id);
    }
}

using SalesGoalsManager.Application.Dto;

namespace SalesGoalsManager.Application.Interfaces
{
    public interface IProdutoRepositorio
    {
        Task<List<ProdutoDto>> ObterTodosAsync();
        /// <returns>Nulo quando o id não existe ou não é um número válido.</returns>
        Task<ProdutoDto?> ObterPorIdAsync(string? id);
        Task AdicionarAsync(ProdutoDto produto);
        Task AtualizarAsync(ProdutoDto produto);
        Task RemoverAsync(string id);
    }
}

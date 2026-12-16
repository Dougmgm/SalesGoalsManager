using SalesGoalsManager.Application.Dto;

namespace SalesGoalsManager.Application.Interfaces
{
    public interface IVendedorRepositorio
    {
        Task<List<VendedorDto>> ObterTodosAsync();
        /// <returns>Nulo quando o id não existe ou não é um número válido.</returns>
        Task<VendedorDto?> ObterPorIdAsync(string? id);
        Task AdicionarAsync(VendedorDto vendedor);
        Task AtualizarAsync(VendedorDto vendedor);
        Task RemoverAsync(string id);
    }
}

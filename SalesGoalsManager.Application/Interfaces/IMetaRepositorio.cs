using SalesGoalsManager.Application.Dto;

namespace SalesGoalsManager.Application.Interfaces
{
    public interface IMetaRepositorio
    {
        Task<List<MetaVendedorDto>> ObterTodasAsync();
        /// <returns>Nulo quando o id não existe ou não é um número válido.</returns>
        Task<MetaVendedorDto?> ObterPorIdAsync(string? id);
        Task AdicionarAsync(MetaVendedorDto meta);
        Task AtualizarAsync(MetaVendedorDto meta);
        Task RemoverAsync(string id);
    }
}

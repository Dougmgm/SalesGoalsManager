using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;

namespace SalesGoalsManager.Application.Consulta
{
    public class VendedorConsulta
    {
        private readonly IVendedorRepositorio _vendedorRepositorio;

        public VendedorConsulta(IVendedorRepositorio vendedorRepositorio)
        {
            _vendedorRepositorio = vendedorRepositorio;
        }

        public Task<List<VendedorDto>> ListarTodosAsync() => _vendedorRepositorio.ObterTodosAsync();

        public Task<VendedorDto?> ObterPorIdAsync(string id) => _vendedorRepositorio.ObterPorIdAsync(id);
    }
}

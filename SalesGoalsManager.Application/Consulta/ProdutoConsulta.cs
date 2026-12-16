using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;

namespace SalesGoalsManager.Application.Consulta
{
    public class ProdutoConsulta
    {
        private readonly IProdutoRepositorio _produtoRepositorio;

        public ProdutoConsulta(IProdutoRepositorio produtoRepositorio)
        {
            _produtoRepositorio = produtoRepositorio;
        }

        public Task<List<ProdutoDto>> ListarTodosAsync() => _produtoRepositorio.ObterTodosAsync();

        public Task<ProdutoDto?> ObterPorIdAsync(string id) => _produtoRepositorio.ObterPorIdAsync(id);
    }
}

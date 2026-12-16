using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;

namespace SalesGoalsManager.Application.Consulta
{
    public class MetaConsulta
    {
        private readonly IMetaRepositorio _metaRepositorio;

        public MetaConsulta(IMetaRepositorio metaRepositorio)
        {
            _metaRepositorio = metaRepositorio;
        }

        public Task<List<MetaVendedorDto>> ListarTodasAsync() => _metaRepositorio.ObterTodasAsync();

        public Task<MetaVendedorDto?> ObterPorIdAsync(string id) => _metaRepositorio.ObterPorIdAsync(id);

        public async Task<List<MetaVendedorDto>> BuscarAsync(string? termo)
        {
            var todas = await _metaRepositorio.ObterTodasAsync();

            if (string.IsNullOrWhiteSpace(termo))
                return todas;

            termo = termo.Trim();

            return todas.Where(x =>
                Contem(x.NomeVendedor, termo) ||
                Contem(x.ProdutoNome, termo) ||
                Contem(x.TipoMeta.ToString(), termo)).ToList();
        }

        private static bool Contem(string? texto, string termo) =>
            texto?.Contains(termo, StringComparison.OrdinalIgnoreCase) == true;
    }
}

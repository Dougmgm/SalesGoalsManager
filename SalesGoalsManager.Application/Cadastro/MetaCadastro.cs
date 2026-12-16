using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;
using SalesGoalsManager.Application.Validacao;

namespace SalesGoalsManager.Application.Cadastro
{
    public class MetaCadastro
    {
        private readonly IMetaRepositorio _metaRepositorio;
        private readonly IProdutoRepositorio _produtoRepositorio;
        private readonly IVendedorRepositorio _vendedorRepositorio;
        private readonly MetaVendedorValidacao _validacao;

        public MetaCadastro(IMetaRepositorio metaRepositorio, IProdutoRepositorio produtoRepositorio,
            IVendedorRepositorio vendedorRepositorio, MetaVendedorValidacao validacao)
        {
            _metaRepositorio = metaRepositorio;
            _produtoRepositorio = produtoRepositorio;
            _vendedorRepositorio = vendedorRepositorio;
            _validacao = validacao;
        }

        public async Task SalvarAsync(MetaVendedorDto meta)
        {
            var produto = await _produtoRepositorio.ObterPorIdAsync(meta.Produto);
            var vendedor = await _vendedorRepositorio.ObterPorIdAsync(meta.Vendedor);
            var metasExistentes = await _metaRepositorio.ObterTodasAsync();

            _validacao.Validar(meta, metasExistentes, produto, vendedor);

            if (string.IsNullOrEmpty(meta.Id))
                await _metaRepositorio.AdicionarAsync(meta);
            else
                await _metaRepositorio.AtualizarAsync(meta);
        }

        public async Task ExcluirAsync(string id)
        {
            await _metaRepositorio.RemoverAsync(id);
        }
    }
}

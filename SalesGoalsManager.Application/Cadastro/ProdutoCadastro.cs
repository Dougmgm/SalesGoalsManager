using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;
using SalesGoalsManager.Application.Validacao;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.Domain.Exceptions;

namespace SalesGoalsManager.Application.Cadastro
{
    public class ProdutoCadastro
    {
        private readonly IProdutoRepositorio _produtoRepositorio;
        private readonly IMetaRepositorio _metaRepositorio;
        private readonly CadastroProdutoValidacao _validacao;

        public ProdutoCadastro(IProdutoRepositorio produtoRepositorio, IMetaRepositorio metaRepositorio, CadastroProdutoValidacao validacao)
        {
            _produtoRepositorio = produtoRepositorio;
            _metaRepositorio = metaRepositorio;
            _validacao = validacao;
        }

        public async Task SalvarAsync(ProdutoDto produto)
        {
            var produtosExistentes = await _produtoRepositorio.ObterTodosAsync();

            _validacao.Validar(produto, produtosExistentes);

            if (string.IsNullOrEmpty(produto.Id))
            {
                await _produtoRepositorio.AdicionarAsync(produto);
                return;
            }

            // Metas em litros exigem produto líquido: não deixar a edição quebrar metas já cadastradas.
            if (produto.Categoria != CategoriaProduto.Liquido)
            {
                var metas = await _metaRepositorio.ObterTodasAsync();

                if (metas.Any(m => m.Produto == produto.Id && m.TipoMeta == TipoMeta.Litros))
                    throw new ValidacaoDadosException(Constantes.MsgProdutoComMetaEmLitros);
            }

            await _produtoRepositorio.AtualizarAsync(produto);
        }

        public async Task ExcluirAsync(string id)
        {
            var metas = await _metaRepositorio.ObterTodasAsync();

            if (metas.Any(m => m.Produto == id))
                throw new ValidacaoDadosException(Constantes.MsgProdutoPossuiMetas);

            await _produtoRepositorio.RemoverAsync(id);
        }
    }
}

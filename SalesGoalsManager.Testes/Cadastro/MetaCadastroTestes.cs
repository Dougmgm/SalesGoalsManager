using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Validacao;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.Domain.Exceptions;
using SalesGoalsManager.Testes.Fakes;

namespace SalesGoalsManager.Testes.Cadastro
{
    public class MetaCadastroTestes
    {
        private readonly MetaRepositorioEmMemoria _metas = new();
        private readonly ProdutoRepositorioEmMemoria _produtos = new();
        private readonly VendedorRepositorioEmMemoria _vendedores = new();
        private readonly MetaCadastro _cadastro;

        private readonly VendedorDto _vendedor;
        private readonly ProdutoDto _barril;
        private readonly ProdutoDto _lata;

        public MetaCadastroTestes()
        {
            _cadastro = new MetaCadastro(_metas, _produtos, _vendedores, new MetaVendedorValidacao());

            _vendedor = _vendedores.Incluir(new VendedorDto { NomeVendedor = "JOÃO" });
            _barril = _produtos.Incluir(new ProdutoDto { NomeProduto = "BARRIL", Categoria = CategoriaProduto.Liquido });
            _lata = _produtos.Incluir(new ProdutoDto { NomeProduto = "LATA", Categoria = CategoriaProduto.Liquido });
        }

        private MetaVendedorDto NovaMeta(ProdutoDto produto, TipoMeta tipo = TipoMeta.Monetario, Periodicidade periodicidade = Periodicidade.Mensal) => new()
        {
            Vendedor = _vendedor.Id,
            Produto = produto.Id,
            TipoMeta = tipo,
            Periodicidade = periodicidade,
            ValorMeta = 100
        };

        [Fact]
        public async Task SalvarAsync_Deve_Adicionar_Meta_Nova_Valida()
        {
            await _cadastro.SalvarAsync(NovaMeta(_barril));

            var meta = Assert.Single(_metas.Metas);
            Assert.Equal(_vendedor.Id, meta.Vendedor);
            Assert.Equal(_barril.Id, meta.Produto);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Atualizar_Quando_Meta_Possui_Id()
        {
            var existente = _metas.Incluir(NovaMeta(_barril));

            var editada = NovaMeta(_barril);
            editada.Id = existente.Id;
            editada.ValorMeta = 999;

            await _cadastro.SalvarAsync(editada);

            var meta = Assert.Single(_metas.Metas);
            Assert.Equal(999, meta.ValorMeta);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Lancar_Excecao_Quando_Vendedor_Nao_Existe()
        {
            var meta = NovaMeta(_barril);
            meta.Vendedor = "99";

            var excecao = await Assert.ThrowsAsync<ValidacaoDadosException>(() => _cadastro.SalvarAsync(meta));

            Assert.Contains(Constantes.MsgVendedorNaoPreenchido, excecao.Message);
            Assert.Empty(_metas.Metas);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Lancar_Excecao_Quando_Produto_Nao_Existe()
        {
            var meta = NovaMeta(_barril);
            meta.Produto = "99";

            var excecao = await Assert.ThrowsAsync<ValidacaoDadosException>(() => _cadastro.SalvarAsync(meta));

            Assert.Contains(Constantes.MsgProdutoNaoPreenchido, excecao.Message);
            Assert.Empty(_metas.Metas);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Bloquear_Meta_Repetida_Para_Mesmo_Vendedor_Produto_E_Periodicidade()
        {
            _metas.Incluir(NovaMeta(_barril, TipoMeta.Monetario));

            var excecao = await Assert.ThrowsAsync<ValidacaoDadosException>(
                () => _cadastro.SalvarAsync(NovaMeta(_barril, TipoMeta.Unidades)));

            Assert.Contains(Constantes.MsgMetaVendedorCadastrada, excecao.Message);
            Assert.Single(_metas.Metas);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Permitir_Varias_Metas_Do_Mesmo_TipoMeta_Para_O_Mesmo_Vendedor()
        {
            await _cadastro.SalvarAsync(NovaMeta(_barril, TipoMeta.Monetario));
            await _cadastro.SalvarAsync(NovaMeta(_lata, TipoMeta.Monetario));
            await _cadastro.SalvarAsync(NovaMeta(_barril, TipoMeta.Monetario, Periodicidade.Semanal));

            Assert.Equal(3, _metas.Metas.Count);
        }

        [Fact]
        public async Task ExcluirAsync_Deve_Remover_Meta()
        {
            var meta = _metas.Incluir(NovaMeta(_barril));

            await _cadastro.ExcluirAsync(meta.Id);

            Assert.Empty(_metas.Metas);
        }
    }
}

using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Validacao;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.Domain.Exceptions;
using SalesGoalsManager.Testes.Fakes;

namespace SalesGoalsManager.Testes.Cadastro
{
    public class ProdutoCadastroTestes
    {
        private readonly MetaRepositorioEmMemoria _metas = new();
        private readonly ProdutoRepositorioEmMemoria _produtos = new();
        private readonly ProdutoCadastro _cadastro;

        public ProdutoCadastroTestes()
        {
            _cadastro = new ProdutoCadastro(_produtos, _metas, new CadastroProdutoValidacao());
        }

        private ProdutoDto IncluirBarril() =>
            _produtos.Incluir(new ProdutoDto { NomeProduto = "BARRIL", Categoria = CategoriaProduto.Liquido });

        private void IncluirMeta(ProdutoDto produto, TipoMeta tipo) =>
            _metas.Incluir(new MetaVendedorDto { Vendedor = "1", Produto = produto.Id, TipoMeta = tipo, Periodicidade = Periodicidade.Mensal, ValorMeta = 10 });

        private static ProdutoDto Copia(ProdutoDto p, CategoriaProduto categoria) =>
            new() { Id = p.Id, NomeProduto = p.NomeProduto, Categoria = categoria };

        [Fact]
        public async Task SalvarAsync_Deve_Adicionar_Produto_Novo()
        {
            await _cadastro.SalvarAsync(new ProdutoDto { NomeProduto = "LATA", Categoria = CategoriaProduto.Liquido });

            Assert.Single(_produtos.Produtos);
        }

        [Fact]
        public async Task SalvarAsync_Nao_Deve_Gravar_Produto_Invalido()
        {
            await Assert.ThrowsAsync<ValidacaoDadosException>(
                () => _cadastro.SalvarAsync(new ProdutoDto { NomeProduto = "LATA", Categoria = null }));

            Assert.Empty(_produtos.Produtos);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Bloquear_Mudanca_Para_Nao_Liquido_Quando_Produto_Tem_Meta_Em_Litros()
        {
            var barril = IncluirBarril();
            IncluirMeta(barril, TipoMeta.Litros);

            var excecao = await Assert.ThrowsAsync<ValidacaoDadosException>(
                () => _cadastro.SalvarAsync(Copia(barril, CategoriaProduto.Diversos)));

            Assert.Equal(Constantes.MsgProdutoComMetaEmLitros, excecao.Message);
            Assert.Equal(CategoriaProduto.Liquido, Assert.Single(_produtos.Produtos).Categoria);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Permitir_Mudanca_Para_Nao_Liquido_Quando_Metas_Nao_Sao_Em_Litros()
        {
            var barril = IncluirBarril();
            IncluirMeta(barril, TipoMeta.Unidades);

            await _cadastro.SalvarAsync(Copia(barril, CategoriaProduto.Diversos));

            Assert.Equal(CategoriaProduto.Diversos, Assert.Single(_produtos.Produtos).Categoria);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Permitir_Editar_Produto_Liquido_Com_Meta_Em_Litros()
        {
            var barril = IncluirBarril();
            IncluirMeta(barril, TipoMeta.Litros);

            var editado = Copia(barril, CategoriaProduto.Liquido);
            editado.NomeProduto = "BARRIL 50L";

            await _cadastro.SalvarAsync(editado);

            Assert.Equal("BARRIL 50L", Assert.Single(_produtos.Produtos).NomeProduto);
        }

        [Fact]
        public async Task ExcluirAsync_Deve_Bloquear_Quando_Produto_Possui_Metas()
        {
            var barril = IncluirBarril();
            IncluirMeta(barril, TipoMeta.Unidades);

            var excecao = await Assert.ThrowsAsync<ValidacaoDadosException>(() => _cadastro.ExcluirAsync(barril.Id));

            Assert.Equal(Constantes.MsgProdutoPossuiMetas, excecao.Message);
            Assert.Single(_produtos.Produtos);
        }

        [Fact]
        public async Task ExcluirAsync_Deve_Remover_Produto_Sem_Metas()
        {
            var barril = IncluirBarril();

            await _cadastro.ExcluirAsync(barril.Id);

            Assert.Empty(_produtos.Produtos);
        }
    }
}

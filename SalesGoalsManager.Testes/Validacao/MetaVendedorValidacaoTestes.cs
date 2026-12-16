using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Validacao;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.Domain.Exceptions;

namespace SalesGoalsManager.Testes.Validacao
{
    public class MetaVendedorValidacaoTestes
    {
        private readonly MetaVendedorValidacao _validacao = new();

        private static MetaVendedorDto CriarMetaValida()
        {
            return new MetaVendedorDto
            {
                Id = "1",
                Vendedor = "1",
                NomeVendedor = "João da Silva",
                Produto = "1",
                Periodicidade = Periodicidade.Mensal,
                TipoMeta = TipoMeta.Monetario,
                ValorMeta = 1500
            };
        }

        private static VendedorDto CriarVendedor() => new() { Id = "1", NomeVendedor = "João da Silva" };

        private static ProdutoDto CriarProdutoLiquido() => new() { Id = "1", NomeProduto = "Barris", Categoria = CategoriaProduto.Liquido };

        private static ProdutoDto CriarProdutoDiverso() => new() { Id = "3", NomeProduto = "Acessórios e Produtos", Categoria = CategoriaProduto.Diversos };

        private void Validar(MetaVendedorDto meta, ProdutoDto? produto, params MetaVendedorDto[] metasExistentes) =>
            _validacao.Validar(meta, metasExistentes, produto, CriarVendedor());

        [Fact]
        public void Validar_Deve_Lancar_Excecao_Quando_Vendedor_Nao_Encontrado()
        {
            var meta = CriarMetaValida();

            var excecao = Assert.Throws<ValidacaoDadosException>(
                () => _validacao.Validar(meta, [], CriarProdutoLiquido(), vendedor: null));

            Assert.Contains(Constantes.MsgVendedorNaoPreenchido, excecao.Message);
        }

        [Fact]
        public void Validar_Deve_Lancar_Excecao_Quando_Produto_Nao_Informado()
        {
            var excecao = Assert.Throws<ValidacaoDadosException>(() => Validar(CriarMetaValida(), produto: null));

            Assert.Contains(Constantes.MsgProdutoNaoPreenchido, excecao.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Validar_Deve_Lancar_Excecao_Quando_Valor_Meta_Menor_Ou_Igual_Zero(decimal valorInvalido)
        {
            var meta = CriarMetaValida();
            meta.ValorMeta = valorInvalido;

            var excecao = Assert.Throws<ValidacaoDadosException>(() => Validar(meta, CriarProdutoLiquido()));

            Assert.Contains(Constantes.MsgValorMetaNaoPreenchida, excecao.Message);
        }

        [Fact]
        public void Validar_Deve_Lancar_Excecao_Quando_Tipo_Meta_Nao_Preenchido()
        {
            var meta = CriarMetaValida();
            meta.TipoMeta = default;

            var excecao = Assert.Throws<ValidacaoDadosException>(() => Validar(meta, CriarProdutoLiquido()));

            Assert.Contains(Constantes.MsgTipoMetaNaoPreenchida, excecao.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(99)]
        [InlineData(-1)]
        public void Validar_Deve_Lancar_Excecao_Quando_Periodicidade_Invalida_Ou_Nao_Preenchida(int periodicidadeInvalida)
        {
            var meta = CriarMetaValida();
            meta.Periodicidade = (Periodicidade)periodicidadeInvalida;

            var excecao = Assert.Throws<ValidacaoDadosException>(() => Validar(meta, CriarProdutoLiquido()));

            Assert.Contains(Constantes.MsgPeriodicidadeNaoPreenchida, excecao.Message);
        }

        [Fact]
        public void Validar_Deve_Lancar_Excecao_Quando_Tipo_Meta_Litros_Para_Produto_Nao_Liquido()
        {
            var meta = CriarMetaValida();
            meta.TipoMeta = TipoMeta.Litros;

            var excecao = Assert.Throws<ValidacaoDadosException>(() => Validar(meta, CriarProdutoDiverso()));

            Assert.Contains(Constantes.MsgMetaLitrosParaProdutoLiquido, excecao.Message);
        }

        [Fact]
        public void Validar_Nao_Deve_Lancar_Excecao_Quando_Tipo_Meta_Litros_Para_Produto_Liquido()
        {
            var meta = CriarMetaValida();
            meta.TipoMeta = TipoMeta.Litros;

            Assert.Null(Record.Exception(() => Validar(meta, CriarProdutoLiquido())));
        }

        [Theory]
        [InlineData(TipoMeta.Monetario)]
        [InlineData(TipoMeta.Unidades)]
        public void Validar_Nao_Deve_Restringir_Produto_Quando_Tipo_Meta_Nao_For_Litros(TipoMeta tipoMeta)
        {
            var meta = CriarMetaValida();
            meta.TipoMeta = tipoMeta;

            Assert.Null(Record.Exception(() => Validar(meta, CriarProdutoDiverso())));
        }

        [Fact]
        public void Validar_Deve_Lancar_Excecao_Quando_Meta_Ja_Existe_Para_Mesmo_Vendedor_Produto_E_Periodicidade()
        {
            var metaExistente = CriarMetaValida();
            metaExistente.Id = "999";

            var excecao = Assert.Throws<ValidacaoDadosException>(() => Validar(CriarMetaValida(), CriarProdutoLiquido(), metaExistente));

            Assert.Contains(Constantes.MsgMetaVendedorCadastrada, excecao.Message);
        }

        [Fact]
        public void Validar_Deve_Lancar_Excecao_Quando_Meta_Repetida_Mesmo_Com_Tipo_Meta_Diferente()
        {
            // Decisão de negócio: TipoMeta não faz parte da chave de unicidade.
            var metaExistente = CriarMetaValida();
            metaExistente.Id = "999";
            metaExistente.TipoMeta = TipoMeta.Unidades;

            var excecao = Assert.Throws<ValidacaoDadosException>(() => Validar(CriarMetaValida(), CriarProdutoLiquido(), metaExistente));

            Assert.Contains(Constantes.MsgMetaVendedorCadastrada, excecao.Message);
        }

        [Fact]
        public void Validar_Nao_Deve_Lancar_Excecao_Quando_Editando_A_Mesma_Meta_Existente()
        {
            var meta = CriarMetaValida();

            Assert.Null(Record.Exception(() => Validar(meta, CriarProdutoLiquido(), meta)));
        }

        [Fact]
        public void Validar_Nao_Deve_Lancar_Excecao_Quando_Todos_Os_Campos_Validos_E_Nenhuma_Duplicidade()
        {
            Assert.Null(Record.Exception(() => Validar(CriarMetaValida(), CriarProdutoLiquido())));
        }

        [Fact]
        public void Validar_Deve_Acumular_Multiplos_Erros_Quando_Varios_Campos_Invalidos()
        {
            var meta = new MetaVendedorDto { Id = "1", TipoMeta = default, ValorMeta = 0 };

            var excecao = Assert.Throws<ValidacaoDadosException>(
                () => _validacao.Validar(meta, [], produto: null, vendedor: null));

            Assert.Contains(Constantes.MsgVendedorNaoPreenchido, excecao.Message);
            Assert.Contains(Constantes.MsgProdutoNaoPreenchido, excecao.Message);
            Assert.Contains(Constantes.MsgValorMetaNaoPreenchida, excecao.Message);
            Assert.Contains(Constantes.MsgTipoMetaNaoPreenchida, excecao.Message);
            Assert.Contains(Constantes.MsgPeriodicidadeNaoPreenchida, excecao.Message);
        }

        [Fact]
        public void Validar_Meta_Repetida_Deve_Adicionar_Erro_Quando_Existe_Meta_Com_Mesmo_Vendedor_Produto_E_Periodicidade()
        {
            var metaExistente = CriarMetaValida();
            metaExistente.Id = "999";
            var erros = new List<string>();

            _validacao.ValidarMetaRepetida(CriarMetaValida(), [metaExistente], erros);

            Assert.Contains(Constantes.MsgMetaVendedorCadastrada, erros);
        }

        [Fact]
        public void Validar_Meta_Repetida_Compara_Pelo_Id_Do_Vendedor_E_Nao_Pelo_Nome()
        {
            // Dois vendedores diferentes podem ter o mesmo nome exibido; a unicidade é pelo Id (igual ao índice do banco).
            var metaExistente = CriarMetaValida();
            metaExistente.Id = "999";
            metaExistente.Vendedor = "2";
            var erros = new List<string>();

            _validacao.ValidarMetaRepetida(CriarMetaValida(), [metaExistente], erros);

            Assert.Empty(erros);
        }

        [Fact]
        public void Validar_Meta_Repetida_Nao_Deve_Adicionar_Erro_Quando_Id_For_O_Mesmo()
        {
            var meta = CriarMetaValida();
            var erros = new List<string>();

            _validacao.ValidarMetaRepetida(meta, [meta], erros);

            Assert.Empty(erros);
        }

        [Fact]
        public void Validar_Meta_Repetida_Nao_Deve_Adicionar_Erro_Quando_Periodicidade_For_Diferente()
        {
            var metaExistente = CriarMetaValida();
            metaExistente.Id = "999";
            metaExistente.Periodicidade = Periodicidade.Semanal;
            var erros = new List<string>();

            _validacao.ValidarMetaRepetida(CriarMetaValida(), [metaExistente], erros);

            Assert.Empty(erros);
        }

        [Fact]
        public void Validar_Meta_Repetida_Nao_Deve_Adicionar_Erro_Quando_Produto_For_Diferente()
        {
            var metaExistente = CriarMetaValida();
            metaExistente.Id = "999";
            metaExistente.Produto = "2";
            var erros = new List<string>();

            _validacao.ValidarMetaRepetida(CriarMetaValida(), [metaExistente], erros);

            Assert.Empty(erros);
        }
    }
}

using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.Testes.Fakes;

namespace SalesGoalsManager.Testes.Consulta
{
    public class MetaConsultaTestes
    {
        private readonly MetaRepositorioEmMemoria _metas = new();
        private readonly MetaConsulta _consulta;

        public MetaConsultaTestes()
        {
            _consulta = new MetaConsulta(_metas);

            _metas.Incluir(new MetaVendedorDto { NomeVendedor = "JOÃO SILVA", ProdutoNome = "BARRIL", TipoMeta = TipoMeta.Litros });
            _metas.Incluir(new MetaVendedorDto { NomeVendedor = "MARIA SOUZA", ProdutoNome = "CHAVEIRO", TipoMeta = TipoMeta.Unidades });
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task BuscarAsync_Sem_Termo_Deve_Retornar_Todas(string? termo)
        {
            Assert.Equal(2, (await _consulta.BuscarAsync(termo)).Count);
        }

        [Theory]
        [InlineData("joão")]        // nome do vendedor, sem diferenciar maiúsculas
        [InlineData(" barril ")]    // nome do produto, ignorando espaços
        [InlineData("LITROS")]      // tipo de meta
        public async Task BuscarAsync_Deve_Filtrar_Por_Vendedor_Produto_Ou_Tipo(string termo)
        {
            var resultado = Assert.Single(await _consulta.BuscarAsync(termo));

            Assert.Equal("JOÃO SILVA", resultado.NomeVendedor);
        }

        [Fact]
        public async Task BuscarAsync_Sem_Correspondencia_Deve_Retornar_Vazio()
        {
            Assert.Empty(await _consulta.BuscarAsync("inexistente"));
        }

        [Fact]
        public async Task BuscarAsync_Nao_Deve_Falhar_Com_Nomes_Nulos()
        {
            _metas.Incluir(new MetaVendedorDto { TipoMeta = TipoMeta.Monetario });

            var resultado = Assert.Single(await _consulta.BuscarAsync("monetario"));

            Assert.Null(resultado.NomeVendedor);
        }

        [Fact]
        public async Task ObterPorIdAsync_Deve_Retornar_Meta_Ou_Nulo()
        {
            Assert.NotNull(await _consulta.ObterPorIdAsync("1"));
            Assert.Null(await _consulta.ObterPorIdAsync("99"));
        }
    }
}

using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Validacao;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.Domain.Exceptions;
using SalesGoalsManager.Testes.Fakes;

namespace SalesGoalsManager.Testes.Cadastro
{
    public class VendedorCadastroTestes
    {
        private readonly MetaRepositorioEmMemoria _metas = new();
        private readonly VendedorRepositorioEmMemoria _vendedores = new();
        private readonly VendedorCadastro _cadastro;

        public VendedorCadastroTestes()
        {
            _cadastro = new VendedorCadastro(_vendedores, _metas, new CadastroVendedorValidacao());
        }

        [Fact]
        public async Task SalvarAsync_Deve_Adicionar_Vendedor_Novo()
        {
            await _cadastro.SalvarAsync(new VendedorDto { NomeVendedor = "MARIA" });

            Assert.Equal("MARIA", Assert.Single(_vendedores.Vendedores).NomeVendedor);
        }

        [Fact]
        public async Task SalvarAsync_Deve_Atualizar_Nome_Quando_Vendedor_Possui_Id()
        {
            var vendedor = _vendedores.Incluir(new VendedorDto { NomeVendedor = "MARIA" });

            await _cadastro.SalvarAsync(new VendedorDto { Id = vendedor.Id, NomeVendedor = "MARIA SILVA" });

            Assert.Equal("MARIA SILVA", Assert.Single(_vendedores.Vendedores).NomeVendedor);
        }

        [Fact]
        public async Task SalvarAsync_Nao_Deve_Gravar_Vendedor_Com_Nome_Duplicado()
        {
            _vendedores.Incluir(new VendedorDto { NomeVendedor = "MARIA" });

            await Assert.ThrowsAsync<ValidacaoDadosException>(() => _cadastro.SalvarAsync(new VendedorDto { NomeVendedor = "maria" }));

            Assert.Single(_vendedores.Vendedores);
        }

        [Fact]
        public async Task ExcluirAsync_Deve_Bloquear_Quando_Vendedor_Possui_Metas()
        {
            var vendedor = _vendedores.Incluir(new VendedorDto { NomeVendedor = "MARIA" });
            _metas.Incluir(new MetaVendedorDto { Vendedor = vendedor.Id, Produto = "1", TipoMeta = TipoMeta.Monetario, Periodicidade = Periodicidade.Mensal, ValorMeta = 10 });

            var excecao = await Assert.ThrowsAsync<ValidacaoDadosException>(() => _cadastro.ExcluirAsync(vendedor.Id));

            Assert.Equal(Constantes.MsgVendedorPossuiMetas, excecao.Message);
            Assert.Single(_vendedores.Vendedores);
        }

        [Fact]
        public async Task ExcluirAsync_Deve_Remover_Vendedor_Sem_Metas()
        {
            var vendedor = _vendedores.Incluir(new VendedorDto { NomeVendedor = "MARIA" });

            await _cadastro.ExcluirAsync(vendedor.Id);

            Assert.Empty(_vendedores.Vendedores);
        }
    }
}

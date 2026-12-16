using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;
using SalesGoalsManager.Application.Validacao;
using SalesGoalsManager.Domain.Exceptions;

namespace SalesGoalsManager.Application.Cadastro
{
    public class VendedorCadastro
    {
        private readonly IVendedorRepositorio _vendedorRepositorio;
        private readonly IMetaRepositorio _metaRepositorio;
        private readonly CadastroVendedorValidacao _validacao;

        public VendedorCadastro(IVendedorRepositorio vendedorRepositorio, IMetaRepositorio metaRepositorio, CadastroVendedorValidacao validacao)
        {
            _vendedorRepositorio = vendedorRepositorio;
            _metaRepositorio = metaRepositorio;
            _validacao = validacao;
        }

        public async Task SalvarAsync(VendedorDto vendedor)
        {
            var vendedoresExistentes = await _vendedorRepositorio.ObterTodosAsync();

            _validacao.Validar(vendedor, vendedoresExistentes);

            if (string.IsNullOrEmpty(vendedor.Id))
                await _vendedorRepositorio.AdicionarAsync(vendedor);
            else
                await _vendedorRepositorio.AtualizarAsync(vendedor);
        }

        public async Task ExcluirAsync(string id)
        {
            var metas = await _metaRepositorio.ObterTodasAsync();

            if (metas.Any(m => m.Vendedor == id))
                throw new ValidacaoDadosException(Constantes.MsgVendedorPossuiMetas);

            await _vendedorRepositorio.RemoverAsync(id);
        }
    }
}

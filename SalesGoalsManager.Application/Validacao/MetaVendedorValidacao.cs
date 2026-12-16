using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Extensoes;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.Domain.Exceptions;

namespace SalesGoalsManager.Application.Validacao
{
    public class MetaVendedorValidacao
    {
        /// <param name="vendedor">Vendedor encontrado pelo Id informado em <c>meta.Vendedor</c>; nulo se não existir.</param>
        /// <param name="produto">Produto encontrado pelo Id informado em <c>meta.Produto</c>; nulo se não existir.</param>
        public void Validar(MetaVendedorDto meta, IEnumerable<MetaVendedorDto> metasExistentes, ProdutoDto? produto, VendedorDto? vendedor)
        {
            var erros = new List<string>();

            if (vendedor.IsNull())
                erros.Add(Constantes.MsgVendedorNaoPreenchido);

            if (produto.IsNull())
                erros.Add(Constantes.MsgProdutoNaoPreenchido);

            if (meta.ValorMeta <= 0)
                erros.Add(Constantes.MsgValorMetaNaoPreenchida);

            if (meta.TipoMeta.IsEmpty())
                erros.Add(Constantes.MsgTipoMetaNaoPreenchida);

            if (!Enum.IsDefined(meta.Periodicidade))
                erros.Add(Constantes.MsgPeriodicidadeNaoPreenchida);

            if (produto is not null)
                ValidarCompatibilidadeTipoMetaProduto(meta, produto, erros);

            ValidarMetaRepetida(meta, metasExistentes, erros);

            if (erros.Count != 0)
                throw new ValidacaoDadosException(string.Join(Environment.NewLine, erros));
        }

        // Unicidade: Vendedor + Produto + Periodicidade (TipoMeta não entra na chave), igual ao índice único do banco.
        public void ValidarMetaRepetida(MetaVendedorDto meta, IEnumerable<MetaVendedorDto> metasExistentes, List<string> erros)
        {
            bool jaExiste = metasExistentes.Any(m =>
                m.Id != meta.Id &&
                m.Vendedor == meta.Vendedor &&
                m.Produto == meta.Produto &&
                m.Periodicidade == meta.Periodicidade);

            if (jaExiste)
                erros.Add(Constantes.MsgMetaVendedorCadastrada);
        }

        private static void ValidarCompatibilidadeTipoMetaProduto(MetaVendedorDto meta, ProdutoDto produto, List<string> erros)
        {
            if (meta.TipoMeta == TipoMeta.Litros && produto.Categoria != CategoriaProduto.Liquido)
                erros.Add(Constantes.MsgMetaLitrosParaProdutoLiquido);
        }
    }
}

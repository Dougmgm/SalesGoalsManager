using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Extensoes;
using SalesGoalsManager.Domain.Exceptions;

namespace SalesGoalsManager.Application.Validacao
{
    public class CadastroProdutoValidacao
    {
        public void Validar(ProdutoDto produto, List<ProdutoDto> produtosExistentes)
        {
            var erros = new List<string>();

            if (produto.NomeProduto.IsNullOrEmpty())
                erros.Add(Constantes.MsgNomeProdutoNaoPreenchido);

            if (produto.Categoria is null || !Enum.IsDefined(produto.Categoria.Value))
                erros.Add(Constantes.MsgCategoriaNaoSelecionada);

            bool nomeDuplicado = produtosExistentes.Any(p =>
                p.Id != produto.Id &&
                p.NomeProduto.Trim().Equals(produto.NomeProduto?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (nomeDuplicado)
                erros.Add(Constantes.MsgProdutoMesmoNome);

            if (erros.Count != 0)
                throw new ValidacaoDadosException(string.Join(Environment.NewLine, erros));
        }
    }
}

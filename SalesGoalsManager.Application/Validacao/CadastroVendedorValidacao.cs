using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Extensoes;
using SalesGoalsManager.Domain.Exceptions;

namespace SalesGoalsManager.Application.Validacao
{
    public class CadastroVendedorValidacao
    {
        public void Validar(VendedorDto vendedor, List<VendedorDto> vendedoresExistentes)
        {
            var erros = new List<string>();

            if (vendedor.NomeVendedor.IsNullOrEmpty())
                erros.Add(Constantes.MsgNomeVendedorNaoPreenchido);

            bool nomeDuplicado = vendedoresExistentes.Any(v =>
                v.Id != vendedor.Id &&
                v.NomeVendedor.Trim().Equals(vendedor.NomeVendedor?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (nomeDuplicado)
                erros.Add(Constantes.MsgVendedorMesmoNome);

            if (erros.Count != 0)
                throw new ValidacaoDadosException(string.Join(Environment.NewLine, erros));
        }
    }
}

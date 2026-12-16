using SalesGoalsManager.Domain.Enums;

namespace SalesGoalsManager.Domain.Entidades
{
    public class Produto
    {
        public int Id { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public CategoriaProduto Categoria { get; set; }
    }
}

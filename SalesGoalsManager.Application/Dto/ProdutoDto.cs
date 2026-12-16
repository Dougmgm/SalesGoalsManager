using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Domain.Enums;

namespace SalesGoalsManager.Application.Dto
{
    public class ProdutoDto : NotifyPropertyChangedBase
    {
        public string Id { get; set; }

        private string _nomeProduto;
        public string NomeProduto
        {
            get => _nomeProduto;
            set => SetProperty(ref _nomeProduto, value, nameof(NomeProduto));
        }

        // Nulo = categoria não selecionada (Liquido é o valor 0 do enum e não pode servir de "vazio").
        private CategoriaProduto? _categoria;
        public CategoriaProduto? Categoria
        {
            get => _categoria;
            set => SetProperty(ref _categoria, value, nameof(Categoria));
        }
    }
}

using SalesGoalsManager.RegraDeNegocio.Comuns;

namespace SalesGoalsManager.RegraDeNegocio.Dto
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

        private CategoriaProduto _categoria;
        public CategoriaProduto Categoria
        {
            get => _categoria;
            set => SetProperty(ref _categoria, value, nameof(Categoria));
        }

        public enum CategoriaProduto
        {
            Liquido,
            Diversos
        }
    }
}

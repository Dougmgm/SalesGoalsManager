using SalesGoalsManager.Application.Comuns;

namespace SalesGoalsManager.Application.Dto
{
    public class VendedorDto : NotifyPropertyChangedBase
    {
        public string Id { get; set; }

        private string _nomeVendedor;
        public string NomeVendedor
        {
            get => _nomeVendedor;
            set => SetProperty(ref _nomeVendedor, value, nameof(NomeVendedor));
        }
    }
}

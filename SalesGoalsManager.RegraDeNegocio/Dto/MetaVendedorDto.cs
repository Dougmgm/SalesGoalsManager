using SalesGoalsManager.RegraDeNegocio.Comuns;
using SalesGoalsManager.RegraDeNegocio.Dto.Enum;

namespace SalesGoalsManager.RegraDeNegocio.Dto
{
    public class MetaVendedorDto : NotifyPropertyChangedBase
    {
        public string Id { get; set; }

        private string _vendedor;
        public string Vendedor
        {
            get => _vendedor;
            set => SetProperty(ref _vendedor, value, nameof(Vendedor));
        }

        private string _nomeVendedor;
        public string NomeVendedor
        {
            get => _nomeVendedor;
            set => SetProperty(ref _nomeVendedor, value, nameof(NomeVendedor));
        }

        private string _produto;
        public string Produto
        {
            get => _produto;
            set => SetProperty(ref _produto, value, nameof(Produto));
        }

        private string _produtoNome;
        public string ProdutoNome
        {
            get => _produtoNome;
            set => SetProperty(ref _produtoNome, value, nameof(ProdutoNome));
        }

        private Periodicidade _periodicidade;
        public Periodicidade Periodicidade
        {
            get => _periodicidade;
            set => SetProperty(ref _periodicidade, value, nameof(Periodicidade));
        }

        private TipoMeta _tipoMeta;
        public TipoMeta TipoMeta
        {
            get => _tipoMeta;
            set
            {
                if (SetProperty(ref _tipoMeta, value, nameof(TipoMeta)))
                {
                    if (_tipoMeta != TipoMeta.Monetario)
                        ValorMeta = Math.Truncate(ValorMeta);
                }
            }
        }

        private decimal _valorMeta;
        public decimal ValorMeta
        {
            get => _valorMeta;
            set => SetProperty(ref _valorMeta, value, nameof(ValorMeta));
        }
    }
}

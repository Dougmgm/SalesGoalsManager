using SalesGoalsManager.RegraDeNegocio.Cadastro;
using SalesGoalsManager.RegraDeNegocio.Comuns;
using SalesGoalsManager.RegraDeNegocio.Consultas;
using SalesGoalsManager.RegraDeNegocio.Extensoes;
using SalesGoalsManager.WPF.Comuns;
using SalesGoalsManager.WPF.RegraDeNegocio.Dto;
using System.Collections.ObjectModel;
using System.Windows;
using MetaVendedorDto = SalesGoalsManager.WPF.RegraDeNegocio.Dto.MetaVendedorDto;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class TelaInicialViewModel : ViewModelBase
    {
        private readonly MetaConsulta _metaConsulta;
        private readonly MetaCadastro _metaCadastro;
        private readonly Func<CadastroVendedorViewModel> _criarCadastroVendedorViewModel;
        private readonly Func<CadastroProdutoViewModel> _criarCadastroProdutoViewModel;

        public TelaInicialDto Tela { get; set; }
        public ObservableCollection<MetaVendedorDto> ListaMetas { get; set; }

        private ObservableCollection<MetaVendedorDto> _listaFiltrada;
        public ObservableCollection<MetaVendedorDto> ListaFiltrada
        {
            get => _listaFiltrada;
            set => SetProperty(ref _listaFiltrada, value, nameof(ListaFiltrada));
        }

        private string _totalRegistros;
        public string TotalRegistros
        {
            get => _totalRegistros;
            set => SetProperty(ref _totalRegistros, value, nameof(TotalRegistros));
        }

        private MetaVendedorDto _metaSelecionada;
        public MetaVendedorDto MetaSelecionada
        {
            get => _metaSelecionada;
            set => SetProperty(ref _metaSelecionada, value, nameof(MetaSelecionada));
        }

        public TelaInicialViewModel(MetaConsulta metaConsulta, MetaCadastro metaCadastro, 
            Func<CadastroVendedorViewModel> criarCadastroVendedorViewModel, Func<CadastroProdutoViewModel> criarCadastroProdutoViewModel)
        {
            _metaConsulta = metaConsulta;
            _metaCadastro = metaCadastro;
            _criarCadastroVendedorViewModel = criarCadastroVendedorViewModel;
            _criarCadastroProdutoViewModel = criarCadastroProdutoViewModel;

            Tela = new TelaInicialDto();

            CriarComandos();
            _ = CarregarDados();
            DefinirTotalRegistros();
        }

        private async Task CarregarDados()
        {
            try
            {
                var metasRegraDeNegocio = await _metaConsulta.ListarTodasAsync();

                var metasWpf = metasRegraDeNegocio
                    .Select(MetaVendedorMapper.ParaWpf)
                    .ToList();

                ListaMetas = new ObservableCollection<MetaVendedorDto>(metasWpf);
                ListaFiltrada = new ObservableCollection<MetaVendedorDto>(ListaMetas);

                DefinirTotalRegistros();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar as metas: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void CriarComandos()
        {
            _comandos["LimparBusca"] = new RelayCommand(x => LimparBusca());
            _comandos["BuscarMeta"] = new RelayCommand(x => BuscarMeta());
            _comandos["ExcluirMeta"] = new RelayCommand(x => ExcluirMeta());
            _comandos["EditarMeta"] = new RelayCommand(x => EditarMeta());
            _comandos["CadastrarMeta"] = new RelayCommand(x => CadastrarMeta());
            _comandos["CadastrarVendedor"] = new RelayCommand(x => CadastrarVendedor());
            _comandos["CadastrarProduto"] = new RelayCommand(x => CadastrarProduto());
        }

        private async Task CadastrarProduto()
        {
            var viewModel = _criarCadastroProdutoViewModel();

            var form = new CadastroProduto
            { 
                DataContext = viewModel 
            };

            viewModel.FecharJanela = form.Close;

            form.ShowDialog();

            await CarregarDados();
        }

        private async Task CadastrarVendedor()
        {
            var viewModel = _criarCadastroVendedorViewModel();

            var form = new CadastroVendedor 
            {
                DataContext = viewModel 
            };

            viewModel.FecharJanela = form.Close;

            form.ShowDialog();

            await CarregarDados();
        }

        private void DefinirTotalRegistros(ObservableCollection<MetaVendedorDto> listaFiltrada = null)
        {
            var listaAtual = listaFiltrada ?? ListaMetas;

            TotalRegistros = $"{listaAtual?.Count ?? 0} Registro(s)";
        }

        private async Task CadastrarMeta()
        {
            var formCadastrarMeta = new CadastroMeta(ListaMetas);

            formCadastrarMeta.ShowDialog();

            await CarregarDados();
        }

        public void LimparBusca()
        {
            Tela.TextoDeBusca = "";
            ListaFiltrada = new ObservableCollection<MetaVendedorDto>(ListaMetas);
            DefinirTotalRegistros();
        }

        public void BuscarMeta()
        {
            if (Tela.TextoDeBusca.IsNullOrEmpty())
                return;

            string termo = Tela.TextoDeBusca.Trim().ToUpper();

            var filtrado = ListaMetas.Where(x =>
                x.NomeVendedor.ToUpper().Contains(termo) ||
                x.ProdutoNome.ToUpper().Contains(termo) ||
                x.TipoMeta.ToString().ToUpper().Contains(termo)).ToList();

            ListaFiltrada = new ObservableCollection<MetaVendedorDto>(filtrado);
            DefinirTotalRegistros(ListaFiltrada);
        }

        public async Task ExcluirMeta()
        {
            if (MetaSelecionada.IsNull())
            {
                MessageBox.Show(Constantes.MsgSelecionarMeta);
                return;
            }

            if (MessageBox.Show(Constantes.MsgExcluirMeta, "Confirmação", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                await _metaCadastro.ExcluirAsync(MetaSelecionada.Id);

                ListaMetas.Remove(MetaSelecionada);
                ListaFiltrada.Remove(MetaSelecionada);
                DefinirTotalRegistros();
            }
        }

        public async Task EditarMeta()
        {
            if (MetaSelecionada.IsNull())
            {
                MessageBox.Show(Constantes.MsgSelecionarMeta);
                return;
            }

            var formCadastro = new CadastroMeta(MetaSelecionada, ListaMetas);

            formCadastro.ShowDialog();

            await CarregarDados();
        }
    }
}
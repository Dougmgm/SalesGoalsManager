using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.WPF.Comuns;
using System.Collections.ObjectModel;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class TelaInicialViewModel : ViewModelBase
    {
        private readonly MetaConsulta _metaConsulta;
        private readonly MetaCadastro _metaCadastro;
        private readonly Func<ConsultaVendedorViewModel> _criarConsultaVendedorViewModel;
        private readonly Func<ConsultaProdutoViewModel> _criarConsultaProdutoViewModel;
        private readonly Func<MetaVendedorDto?, CadastroMetaViewModel> _criarCadastroMetaViewModel;

        private string _textoDeBusca = "";
        public string TextoDeBusca
        {
            get => _textoDeBusca;
            set => SetProperty(ref _textoDeBusca, value, nameof(TextoDeBusca));
        }

        private ObservableCollection<MetaVendedorDto> _listaFiltrada = new();
        public ObservableCollection<MetaVendedorDto> ListaFiltrada
        {
            get => _listaFiltrada;
            set => SetProperty(ref _listaFiltrada, value, nameof(ListaFiltrada));
        }

        private string _totalRegistros = "";
        public string TotalRegistros
        {
            get => _totalRegistros;
            set => SetProperty(ref _totalRegistros, value, nameof(TotalRegistros));
        }

        private MetaVendedorDto? _metaSelecionada;
        public MetaVendedorDto? MetaSelecionada
        {
            get => _metaSelecionada;
            set => SetProperty(ref _metaSelecionada, value, nameof(MetaSelecionada));
        }

        public TelaInicialViewModel(MetaConsulta metaConsulta, MetaCadastro metaCadastro,
            Func<ConsultaVendedorViewModel> criarConsultaVendedorViewModel,
            Func<ConsultaProdutoViewModel> criarConsultaProdutoViewModel,
            Func<MetaVendedorDto?, CadastroMetaViewModel> criarCadastroMetaViewModel)
        {
            _metaConsulta = metaConsulta;
            _metaCadastro = metaCadastro;
            _criarConsultaVendedorViewModel = criarConsultaVendedorViewModel;
            _criarConsultaProdutoViewModel = criarConsultaProdutoViewModel;
            _criarCadastroMetaViewModel = criarCadastroMetaViewModel;

            CriarComandos();
            _ = CarregarDados();
        }

        public void CriarComandos()
        {
            _comandos["LimparBusca"] = new RelayCommand(async x => await LimparBusca());
            _comandos["BuscarMeta"] = new RelayCommand(async x => await CarregarDados());
            _comandos["ExcluirMeta"] = new RelayCommand(async x => await ExcluirMeta());
            _comandos["EditarMeta"] = new RelayCommand(async x => await EditarMeta());
            _comandos["CadastrarMeta"] = new RelayCommand(async x => await AbrirCadastroMeta(null));
            _comandos["AbrirVendedores"] = new RelayCommand(async x => await AbrirVendedores());
            _comandos["AbrirProdutos"] = new RelayCommand(async x => await AbrirProdutos());
        }

        /// <summary>Recarrega as metas aplicando o texto de busca atual (a regra de busca fica em MetaConsulta).</summary>
        public async Task CarregarDados()
        {
            try
            {
                var metas = await _metaConsulta.BuscarAsync(TextoDeBusca);

                ListaFiltrada = new ObservableCollection<MetaVendedorDto>(metas);
                TotalRegistros = $"{metas.Count} Registro(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar as metas: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task LimparBusca()
        {
            TextoDeBusca = "";
            await CarregarDados();
        }

        private async Task AbrirVendedores()
        {
            var viewModel = _criarConsultaVendedorViewModel();
            var form = new ConsultaVendedor { DataContext = viewModel };
            viewModel.FecharJanela = form.Close;

            form.ShowDialog();

            await CarregarDados(); // nomes exibidos na grade podem ter mudado
        }

        private async Task AbrirProdutos()
        {
            var viewModel = _criarConsultaProdutoViewModel();
            var form = new ConsultaProduto { DataContext = viewModel };
            viewModel.FecharJanela = form.Close;

            form.ShowDialog();

            await CarregarDados();
        }

        private async Task AbrirCadastroMeta(MetaVendedorDto? meta)
        {
            var form = new CadastroMeta(_criarCadastroMetaViewModel(meta));

            form.ShowDialog();

            await CarregarDados();
        }

        public async Task EditarMeta()
        {
            if (MetaSelecionada is null)
            {
                MessageBox.Show(Constantes.MsgSelecionarMeta);
                return;
            }

            await AbrirCadastroMeta(MetaSelecionada);
        }

        public async Task ExcluirMeta()
        {
            if (MetaSelecionada is null)
            {
                MessageBox.Show(Constantes.MsgSelecionarMeta);
                return;
            }

            if (MessageBox.Show(Constantes.MsgExcluirMeta, "Confirmação", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                await _metaCadastro.ExcluirAsync(MetaSelecionada.Id);
                await CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

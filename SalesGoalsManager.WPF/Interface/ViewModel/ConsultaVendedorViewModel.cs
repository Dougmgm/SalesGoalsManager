using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.WPF.Comuns;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class ConsultaVendedorViewModel : ViewModelBase
    {
        public Action? FecharJanela { get; set; }

        private readonly VendedorConsulta _consulta;
        private readonly VendedorCadastro _cadastro;
        private readonly Func<VendedorDto?, CadastroVendedorViewModel> _criarCadastroViewModel;

        private List<VendedorDto> _lista = new();
        public List<VendedorDto> Lista
        {
            get => _lista;
            set => SetProperty(ref _lista, value, nameof(Lista));
        }

        private VendedorDto? _selecionado;
        public VendedorDto? Selecionado
        {
            get => _selecionado;
            set => SetProperty(ref _selecionado, value, nameof(Selecionado));
        }

        public ConsultaVendedorViewModel(VendedorConsulta consulta, VendedorCadastro cadastro, Func<VendedorDto?, CadastroVendedorViewModel> criarCadastroViewModel)
        {
            _consulta = consulta;
            _cadastro = cadastro;
            _criarCadastroViewModel = criarCadastroViewModel;

            _comandos["Adicionar"] = new RelayCommand(async x => await AbrirCadastro(null));
            _comandos["Editar"] = new RelayCommand(async x => await Editar());
            _comandos["Excluir"] = new RelayCommand(async x => await Excluir());
            _comandos["Voltar"] = new RelayCommand(x => FecharJanela?.Invoke());

            _ = CarregarDados();
        }

        public async Task CarregarDados()
        {
            try
            {
                Lista = await _consulta.ListarTodosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar os dados: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task AbrirCadastro(VendedorDto? vendedor)
        {
            var viewModel = _criarCadastroViewModel(vendedor);
            var form = new CadastroVendedor { DataContext = viewModel };
            viewModel.FecharJanela = form.Close;

            form.ShowDialog();

            await CarregarDados();
        }

        private async Task Editar()
        {
            if (Selecionado is null)
            {
                MessageBox.Show(Constantes.MsgSelecionarVendedor);
                return;
            }

            await AbrirCadastro(Selecionado);
        }

        private async Task Excluir()
        {
            if (Selecionado is null)
            {
                MessageBox.Show(Constantes.MsgSelecionarVendedor);
                return;
            }

            if (MessageBox.Show(Constantes.MsgExcluirVendedor, "Confirmação", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                await _cadastro.ExcluirAsync(Selecionado.Id);
                await CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); // ex.: "existem metas vinculadas"
            }
        }
    }
}

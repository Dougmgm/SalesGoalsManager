using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.WPF.Comuns;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class ConsultaProdutoViewModel : ViewModelBase
    {
        public Action? FecharJanela { get; set; }

        private readonly ProdutoConsulta _consulta;
        private readonly ProdutoCadastro _cadastro;
        private readonly Func<ProdutoDto?, CadastroProdutoViewModel> _criarCadastroViewModel;

        private List<ProdutoDto> _lista = new();
        public List<ProdutoDto> Lista
        {
            get => _lista;
            set => SetProperty(ref _lista, value, nameof(Lista));
        }

        private ProdutoDto? _selecionado;
        public ProdutoDto? Selecionado
        {
            get => _selecionado;
            set => SetProperty(ref _selecionado, value, nameof(Selecionado));
        }

        public ConsultaProdutoViewModel(ProdutoConsulta consulta, ProdutoCadastro cadastro, Func<ProdutoDto?, CadastroProdutoViewModel> criarCadastroViewModel)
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

        private async Task AbrirCadastro(ProdutoDto? produto)
        {
            var viewModel = _criarCadastroViewModel(produto);
            var form = new CadastroProduto { DataContext = viewModel };
            viewModel.FecharJanela = form.Close;

            form.ShowDialog();

            await CarregarDados();
        }

        private async Task Editar()
        {
            if (Selecionado is null)
            {
                MessageBox.Show(Constantes.MsgSelecionarProduto);
                return;
            }

            await AbrirCadastro(Selecionado);
        }

        private async Task Excluir()
        {
            if (Selecionado is null)
            {
                MessageBox.Show(Constantes.MsgSelecionarProduto);
                return;
            }

            if (MessageBox.Show(Constantes.MsgExcluirProduto, "Confirmação", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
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

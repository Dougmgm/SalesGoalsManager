using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.WPF.Comuns;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class CadastroMetaViewModel : ViewModelBase
    {
        public Action FecharJanela { get; set; }

        public MetaVendedorDto MetaVendedor { get; set; }

        private readonly bool _modoEdicao;

        private readonly MetaCadastro _metaCadastro;
        private readonly ProdutoConsulta _produtoConsulta;
        private readonly VendedorConsulta _vendedorConsulta;

        private List<ProdutoDto> _listaProdutos;
        public List<ProdutoDto> ListaProdutos
        {
            get => _listaProdutos;
            set => SetProperty(ref _listaProdutos, value, nameof(ListaProdutos));
        }

        private List<VendedorDto> _listaVendedores;
        public List<VendedorDto> ListaVendedores
        {
            get => _listaVendedores;
            set => SetProperty(ref _listaVendedores, value, nameof(ListaVendedores));
        }

        private ProdutoDto _produtoSelecionado;
        public ProdutoDto ProdutoSelecionado
        {
            get => _produtoSelecionado;
            set
            {
                if (SetProperty(ref _produtoSelecionado, value, nameof(ProdutoSelecionado)))
                {
                    MetaVendedor.Produto = value?.Id;
                    MetaVendedor.ProdutoNome = value?.NomeProduto;
                }
            }
        }

        private VendedorDto _vendedorSelecionado;
        public VendedorDto VendedorSelecionado
        {
            get => _vendedorSelecionado;
            set
            {
                if (SetProperty(ref _vendedorSelecionado, value, nameof(VendedorSelecionado)))
                {
                    MetaVendedor.Vendedor = value?.Id;
                    MetaVendedor.NomeVendedor = value?.NomeVendedor;
                }
            }
        }

        public Array ListaPeriodicidades => Enum.GetValues<Periodicidade>();

        public CadastroMetaViewModel(MetaCadastro metaCadastro, ProdutoConsulta produtoConsulta, VendedorConsulta vendedorConsulta,
            MetaVendedorDto? metaSelecionada = null)
        {
            _metaCadastro = metaCadastro;
            _produtoConsulta = produtoConsulta;
            _vendedorConsulta = vendedorConsulta;

            _modoEdicao = metaSelecionada is not null;

            MetaVendedor = _modoEdicao
                ? new MetaVendedorDto
                {
                    Id = metaSelecionada.Id,
                    Vendedor = metaSelecionada.Vendedor,
                    NomeVendedor = metaSelecionada.NomeVendedor,
                    Produto = metaSelecionada.Produto,
                    ProdutoNome = metaSelecionada.ProdutoNome,
                    Periodicidade = metaSelecionada.Periodicidade,
                    ValorMeta = metaSelecionada.ValorMeta,
                    TipoMeta = metaSelecionada.TipoMeta
                }
                : new MetaVendedorDto();

            CriarComandos();
            _ = CarregarDadosIniciaisAsync(preSelecionar: _modoEdicao);
        }

        private async Task CarregarDadosIniciaisAsync(bool preSelecionar)
        {
            try
            {
                ListaProdutos = await _produtoConsulta.ListarTodosAsync();
                ListaVendedores = await _vendedorConsulta.ListarTodosAsync();

                if (preSelecionar)
                {
                    ProdutoSelecionado = ListaProdutos.FirstOrDefault(p => p.Id == MetaVendedor.Produto);
                    VendedorSelecionado = ListaVendedores.FirstOrDefault(v => v.Id == MetaVendedor.Vendedor);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void CriarComandos()
        {
            _comandos["DuplicarValorMeta"] = new RelayCommand(x => DuplicarValorMeta());
            _comandos["Limpar"] = new RelayCommand(x => Limpar());
            _comandos["Voltar"] = new RelayCommand(x => Voltar());
            _comandos["Salvar"] = new RelayCommand(async x => await SalvarAsync());
        }

        public void DuplicarValorMeta()
        {
            MetaVendedor.ValorMeta = MetaVendedor.ValorMeta * 2;
        }

        public void Limpar()
        {
            VendedorSelecionado = null; // limpa Id e nome juntos, mantendo combo e DTO coerentes
            MetaVendedor.ValorMeta = 0;
        }

        public void Voltar()
        {
            if (MessageBox.Show(Constantes.MsgVoltarTelaInicial, "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                FecharJanela?.Invoke();
        }

        public async Task SalvarAsync()
        {
            try
            {
                await _metaCadastro.SalvarAsync(MetaVendedor);

                MessageBox.Show(_modoEdicao ? Constantes.MsgMetaEditadaComSucesso : Constantes.MsgMetaCadastrada);
                FecharJanela?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
using SalesGoalsManager.RegraDeNegocio.Cadastro;
using SalesGoalsManager.RegraDeNegocio.Comuns;
using SalesGoalsManager.RegraDeNegocio.Dto;
using SalesGoalsManager.WPF.Comuns;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class CadastroProdutoViewModel : ViewModelBase
    {
        public Action FecharJanela { get; set; }
        public ProdutoDto Produto { get; set; } = new ProdutoDto();
        public Array ListaCategorias => Enum.GetValues<ProdutoDto.CategoriaProduto>();

        private readonly ProdutoCadastro _produtoCadastro;

        public CadastroProdutoViewModel(ProdutoCadastro produtoCadastro)
        {
            _produtoCadastro = produtoCadastro;

            CriarComandos();
        }

        public void CriarComandos()
        {
            _comandos["Limpar"] = new RelayCommand(x => Limpar());
            _comandos["Voltar"] = new RelayCommand(x => Voltar());
            _comandos["Salvar"] = new RelayCommand(async x => await SalvarAsync());
        }

        public void Limpar()
        {
            Produto.NomeProduto = "";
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
                await _produtoCadastro.SalvarAsync(Produto);

                MessageBox.Show("Produto cadastrado com sucesso.");

                FecharJanela?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
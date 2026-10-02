using SalesGoalsManager.RegraDeNegocio.Cadastro;
using SalesGoalsManager.RegraDeNegocio.Comuns;
using SalesGoalsManager.RegraDeNegocio.Dto;
using SalesGoalsManager.WPF.Comuns;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class CadastroVendedorViewModel : ViewModelBase
    {
        public Action FecharJanela { get; set; }

        public VendedorDto Vendedor { get; set; } = new VendedorDto();

        private readonly VendedorCadastro _vendedorCadastro;

        public CadastroVendedorViewModel(VendedorCadastro vendedorCadastro)
        {
            _vendedorCadastro = vendedorCadastro;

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
            Vendedor.NomeVendedor = "";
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
                await _vendedorCadastro.SalvarAsync(Vendedor);
                MessageBox.Show("Vendedor cadastrado com sucesso.");
                FecharJanela?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
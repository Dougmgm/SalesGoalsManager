using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.WPF.Comuns;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class CadastroVendedorViewModel : ViewModelBase
    {
        public Action? FecharJanela { get; set; }

        public VendedorDto Vendedor { get; }

        public string Titulo => _modoEdicao ? "Editar Vendedor" : "Cadastrar Vendedor";

        private readonly bool _modoEdicao;
        private readonly VendedorCadastro _vendedorCadastro;

        public CadastroVendedorViewModel(VendedorCadastro vendedorCadastro, VendedorDto? vendedorSelecionado = null)
        {
            _vendedorCadastro = vendedorCadastro;
            _modoEdicao = vendedorSelecionado is not null;

            // Cópia: cancelar a edição não pode alterar o item exibido na listagem.
            Vendedor = _modoEdicao
                ? new VendedorDto { Id = vendedorSelecionado!.Id, NomeVendedor = vendedorSelecionado.NomeVendedor }
                : new VendedorDto();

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
                MessageBox.Show(_modoEdicao ? Constantes.MsgVendedorEditado : Constantes.MsgVendedorCadastrado);
                FecharJanela?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

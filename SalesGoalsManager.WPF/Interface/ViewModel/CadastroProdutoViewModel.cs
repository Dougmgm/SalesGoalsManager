using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Domain.Enums;
using SalesGoalsManager.WPF.Comuns;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface.ViewModel
{
    public class CadastroProdutoViewModel : ViewModelBase
    {
        public Action? FecharJanela { get; set; }

        public ProdutoDto Produto { get; }

        public Array ListaCategorias => Enum.GetValues<CategoriaProduto>();

        public string Titulo => _modoEdicao ? "Editar Produto" : "Cadastrar Produto";

        private readonly bool _modoEdicao;
        private readonly ProdutoCadastro _produtoCadastro;

        public CadastroProdutoViewModel(ProdutoCadastro produtoCadastro, ProdutoDto? produtoSelecionado = null)
        {
            _produtoCadastro = produtoCadastro;
            _modoEdicao = produtoSelecionado is not null;

            // Cópia: cancelar a edição não pode alterar o item exibido na listagem.
            Produto = _modoEdicao
                ? new ProdutoDto { Id = produtoSelecionado!.Id, NomeProduto = produtoSelecionado.NomeProduto, Categoria = produtoSelecionado.Categoria }
                : new ProdutoDto();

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
            Produto.Categoria = null;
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
                MessageBox.Show(_modoEdicao ? Constantes.MsgProdutoEditado : Constantes.MsgProdutoCadastrado);
                FecharJanela?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

using SalesGoalsManager.WPF.Interface.ViewModel;
using System.Windows;

namespace SalesGoalsManager.WPF.Interface
{
    public partial class CadastroMeta : Window
    {
        public CadastroMeta(CadastroMetaViewModel viewModel)
        {
            InitializeComponent();

            viewModel.FecharJanela = Close;

            DataContext = viewModel;
        }

        private void TextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }
    }
}
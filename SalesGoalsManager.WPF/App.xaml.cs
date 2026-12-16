using Microsoft.Extensions.DependencyInjection;
using SalesGoalsManager.Application.DependencyInjection;
using SalesGoalsManager.Infrastructure.DependencyInjection;
using SalesGoalsManager.WPF.Interface.ViewModel;
using SalesGoalsManager.WPF.Interface;
using System.Windows;
using SalesGoalsManager.WPF.DependencyInjection;

namespace SalesGoalsManager.WPF
{
    public partial class App : System.Windows.Application
    {
        public static IServiceProvider Services { get; private set; }

        private const string ConnectionString =
            "Server=(localdb)\\mssqllocaldb;Database=SalesGoalsManagerDb;Trusted_Connection=True;TrustServerCertificate=True;";

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show($"Erro não tratado: {args.Exception.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };

            var services = new ServiceCollection();

            services.AddInfrastructure(ConnectionString);
            services.AddApplication();
            services.AddViewModels();                    

            Services = services.BuildServiceProvider();

            var telaInicial = new TelaInicial
            {
                DataContext = Services.GetRequiredService<TelaInicialViewModel>()
            };

            telaInicial.Show();
        }
    }
}

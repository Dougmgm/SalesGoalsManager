using Microsoft.Extensions.DependencyInjection;
using SalesGoalsManager.WPF.Interface.ViewModel;

namespace SalesGoalsManager.WPF.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddViewModels(this IServiceCollection services)
        {
            services.AddTransient<TelaInicialViewModel>();
            services.AddTransient<CadastroMetaViewModel>();
            services.AddTransient<CadastroProdutoViewModel>();
            services.AddTransient<CadastroVendedorViewModel>();

            services.AddTransient<Func<CadastroMetaViewModel>>(provider => () => provider.GetRequiredService<CadastroMetaViewModel>());

            services.AddTransient<Func<CadastroProdutoViewModel>>(provider => () => provider.GetRequiredService<CadastroProdutoViewModel>());

            services.AddTransient<Func<CadastroVendedorViewModel>>(provider => () => provider.GetRequiredService<CadastroVendedorViewModel>());

            return services;
        }
    }
}
using Microsoft.Extensions.DependencyInjection;
using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.WPF.Interface.ViewModel;

namespace SalesGoalsManager.WPF.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddViewModels(this IServiceCollection services)
        {
            services.AddTransient<TelaInicialViewModel>();
            services.AddTransient<ConsultaVendedorViewModel>();
            services.AddTransient<ConsultaProdutoViewModel>();

            services.AddTransient<Func<ConsultaVendedorViewModel>>(provider => () => provider.GetRequiredService<ConsultaVendedorViewModel>());
            services.AddTransient<Func<ConsultaProdutoViewModel>>(provider => () => provider.GetRequiredService<ConsultaProdutoViewModel>());

            // Factories parametrizadas: null = cadastro novo, DTO = edição.
            services.AddTransient<Func<MetaVendedorDto?, CadastroMetaViewModel>>(provider => meta =>
                new CadastroMetaViewModel(
                    provider.GetRequiredService<MetaCadastro>(),
                    provider.GetRequiredService<ProdutoConsulta>(),
                    provider.GetRequiredService<VendedorConsulta>(),
                    meta));

            services.AddTransient<Func<VendedorDto?, CadastroVendedorViewModel>>(provider => vendedor =>
                new CadastroVendedorViewModel(provider.GetRequiredService<VendedorCadastro>(), vendedor));

            services.AddTransient<Func<ProdutoDto?, CadastroProdutoViewModel>>(provider => produto =>
                new CadastroProdutoViewModel(provider.GetRequiredService<ProdutoCadastro>(), produto));

            return services;
        }
    }
}

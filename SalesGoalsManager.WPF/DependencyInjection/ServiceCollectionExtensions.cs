using Microsoft.Extensions.DependencyInjection;
using SalesGoalsManager.RegraDeNegocio.Cadastro;
using SalesGoalsManager.RegraDeNegocio.Consulta;
using SalesGoalsManager.RegraDeNegocio.Dto;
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

            services.AddTransient<Func<MetaVendedorDto, CadastroMetaViewModel>>(provider => meta =>
            {
                var metaCadastro = provider.GetRequiredService<MetaCadastro>();
                var produtoConsulta = provider.GetRequiredService<ProdutoConsulta>();
                var vendedorConsulta = provider.GetRequiredService<VendedorConsulta>();

                return new CadastroMetaViewModel(metaCadastro, produtoConsulta, vendedorConsulta, meta);
            });


            return services;
        }
    }
}
using Microsoft.Extensions.DependencyInjection;
using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Validacao;

namespace SalesGoalsManager.Application.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>Registra as regras de negócio (validações, cadastros e consultas). Não conhece banco de dados.</summary>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<MetaVendedorValidacao>();
            services.AddScoped<CadastroProdutoValidacao>();
            services.AddScoped<CadastroVendedorValidacao>();

            services.AddScoped<MetaCadastro>();
            services.AddScoped<ProdutoCadastro>();
            services.AddScoped<VendedorCadastro>();

            services.AddScoped<MetaConsulta>();
            services.AddScoped<ProdutoConsulta>();
            services.AddScoped<VendedorConsulta>();

            return services;
        }
    }
}

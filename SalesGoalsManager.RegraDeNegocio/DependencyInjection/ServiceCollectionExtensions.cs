using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesGoalsManager.RegraDeNegocio.Cadastro;
using SalesGoalsManager.RegraDeNegocio.Consultas;
using SalesGoalsManager.RegraDeNegocio.Contexto;
using SalesGoalsManager.RegraDeNegocio.Interfaces;
using SalesGoalsManager.RegraDeNegocio.Repositorios;
using SalesGoalsManager.RegraDeNegocio.Validacoes;

namespace SalesGoalsManager.RegraDeNegocio.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRegraDeNegocio(this IServiceCollection services, string connectionString)
        {
            // DbContext
            services.AddDbContext<SalesGoalsManagerDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Repositórios — interface + classe 
            services.AddScoped<IMetaRepositorio, MetaRepositorio>();
            services.AddScoped<MetaRepositorio>();

            services.AddScoped<IProdutoRepositorio, ProdutoRepositorio>();
            services.AddScoped<ProdutoRepositorio>();

            services.AddScoped<IVendedorRepositorio, VendedorRepositorio>();
            services.AddScoped<VendedorRepositorio>();

            // Validadores 
            services.AddScoped<MetaVendedorValidacao>();
            services.AddScoped<CadastroProdutoValidacao>();
            services.AddScoped<CadastroVendedorValidacao>();

            // Classes de Cadastro
            services.AddScoped<MetaCadastro>();
            services.AddScoped<ProdutoCadastro>();
            services.AddScoped<VendedorCadastro>();

            // Classes de consulta 
            services.AddScoped<MetaConsulta>();
            services.AddScoped<ProdutoConsulta>();
            services.AddScoped<VendedorConsulta>();

            return services;
        }
    }
}

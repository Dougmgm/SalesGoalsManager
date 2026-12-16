using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesGoalsManager.Application.Interfaces;
using SalesGoalsManager.Infrastructure.Contexto;
using SalesGoalsManager.Infrastructure.Repositorios;

namespace SalesGoalsManager.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>Registra o acesso a dados (EF Core + SQL Server) que implementa as interfaces da Application.</summary>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            // Factory: cada operação usa um DbContext novo. No WPF não existe escopo por requisição,
            // então um DbContext único viveria a aplicação inteira e acumularia entidades rastreadas.
            services.AddDbContextFactory<SalesGoalsManagerDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IMetaRepositorio, MetaRepositorio>();
            services.AddScoped<IProdutoRepositorio, ProdutoRepositorio>();
            services.AddScoped<IVendedorRepositorio, VendedorRepositorio>();

            return services;
        }
    }
}

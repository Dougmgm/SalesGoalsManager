using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SalesGoalsManager.Infrastructure.Contexto;

namespace SalesGoalsManager.Infrastructure
{
    public class DbContextDesignTimeFactory : IDesignTimeDbContextFactory<SalesGoalsManagerDbContext>
    {
        public SalesGoalsManagerDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<SalesGoalsManagerDbContext>()
                .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=SalesGoalsManagerDb;Trusted_Connection=True;TrustServerCertificate=True;")
                .Options;

            return new SalesGoalsManagerDbContext(options);
        }
    }
}
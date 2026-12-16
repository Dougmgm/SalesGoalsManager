using Microsoft.EntityFrameworkCore;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;
using SalesGoalsManager.Domain.Entidades;
using SalesGoalsManager.Domain.Exceptions;
using SalesGoalsManager.Infrastructure.Contexto;

namespace SalesGoalsManager.Infrastructure.Repositorios
{
    public class VendedorRepositorio : IVendedorRepositorio
    {
        private readonly IDbContextFactory<SalesGoalsManagerDbContext> _contextFactory;

        public VendedorRepositorio(IDbContextFactory<SalesGoalsManagerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<VendedorDto>> ObterTodosAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var vendedores = await context.Vendedores.AsNoTracking().ToListAsync();
            return vendedores.Select(ParaDto).ToList();
        }

        public async Task<VendedorDto?> ObterPorIdAsync(string? id)
        {
            if (!int.TryParse(id, out var chave))
                return null;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var vendedor = await context.Vendedores.FindAsync(chave);
            return vendedor is null ? null : ParaDto(vendedor);
        }

        public async Task AdicionarAsync(VendedorDto dto)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Vendedores.Add(new Vendedor { Nome = dto.NomeVendedor });
            await context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(VendedorDto dto)
        {
            if (!int.TryParse(dto.Id, out var chave))
                return;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var entidade = await context.Vendedores.FindAsync(chave);
            if (entidade is null) return;

            entidade.Nome = dto.NomeVendedor;
            await context.SaveChangesAsync();
        }

        public async Task RemoverAsync(string id)
        {
            if (!int.TryParse(id, out var chave))
                return;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var entidade = await context.Vendedores.FindAsync(chave);
            if (entidade is null) return;

            context.Vendedores.Remove(entidade);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException) // FK Restrict: uma meta foi vinculada entre a checagem da regra e a exclusão.
            {
                throw new ValidacaoDadosException(Constantes.MsgVendedorPossuiMetas);
            }
        }

        private static VendedorDto ParaDto(Vendedor vendedor)
        {
            return new VendedorDto
            {
                Id = vendedor.Id.ToString(),
                NomeVendedor = vendedor.Nome
            };
        }
    }
}

using Microsoft.EntityFrameworkCore;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;
using SalesGoalsManager.Domain.Entidades;
using SalesGoalsManager.Domain.Exceptions;
using SalesGoalsManager.Infrastructure.Contexto;

namespace SalesGoalsManager.Infrastructure.Repositorios
{
    public class ProdutoRepositorio : IProdutoRepositorio
    {
        private readonly IDbContextFactory<SalesGoalsManagerDbContext> _contextFactory;

        public ProdutoRepositorio(IDbContextFactory<SalesGoalsManagerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<ProdutoDto>> ObterTodosAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var produtos = await context.Produtos.AsNoTracking().ToListAsync();
            return produtos.Select(ParaDto).ToList();
        }

        public async Task<ProdutoDto?> ObterPorIdAsync(string? id)
        {
            if (!int.TryParse(id, out var chave))
                return null;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var produto = await context.Produtos.FindAsync(chave);
            return produto is null ? null : ParaDto(produto);
        }

        public async Task AdicionarAsync(ProdutoDto dto)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Produtos.Add(new Produto
            {
                NomeProduto = dto.NomeProduto,
                Categoria = dto.Categoria!.Value
            });

            await context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(ProdutoDto dto)
        {
            if (!int.TryParse(dto.Id, out var chave))
                return;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var entidade = await context.Produtos.FindAsync(chave);
            if (entidade is null) return;

            entidade.NomeProduto = dto.NomeProduto;
            entidade.Categoria = dto.Categoria!.Value;

            await context.SaveChangesAsync();
        }

        public async Task RemoverAsync(string id)
        {
            if (!int.TryParse(id, out var chave))
                return;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var entidade = await context.Produtos.FindAsync(chave);
            if (entidade is null) return;

            context.Produtos.Remove(entidade);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException) // FK Restrict: uma meta foi vinculada entre a checagem da regra e a exclusão.
            {
                throw new ValidacaoDadosException(Constantes.MsgProdutoPossuiMetas);
            }
        }

        private static ProdutoDto ParaDto(Produto produto)
        {
            return new ProdutoDto
            {
                Id = produto.Id.ToString(),
                NomeProduto = produto.NomeProduto,
                Categoria = produto.Categoria
            };
        }
    }
}

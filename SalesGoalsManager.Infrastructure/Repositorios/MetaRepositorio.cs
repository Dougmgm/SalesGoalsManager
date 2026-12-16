using Microsoft.EntityFrameworkCore;
using SalesGoalsManager.Application.Comuns;
using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;
using SalesGoalsManager.Domain.Entidades;
using SalesGoalsManager.Domain.Exceptions;
using SalesGoalsManager.Infrastructure.Contexto;

namespace SalesGoalsManager.Infrastructure.Repositorios
{
    public class MetaRepositorio : IMetaRepositorio
    {
        private const string IndiceUnicoMeta = "IX_Meta_VendedorId_ProdutoId_Periodicidade";

        private readonly IDbContextFactory<SalesGoalsManagerDbContext> _contextFactory;

        public MetaRepositorio(IDbContextFactory<SalesGoalsManagerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<MetaVendedorDto>> ObterTodasAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var metas = await context.Metas
                .AsNoTracking()
                .Include(m => m.Vendedor)
                .Include(m => m.Produto)
                .ToListAsync();

            return metas.Select(ParaDto).ToList();
        }

        public async Task<MetaVendedorDto?> ObterPorIdAsync(string? id)
        {
            if (!int.TryParse(id, out var chave))
                return null;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var meta = await context.Metas
                .AsNoTracking()
                .Include(m => m.Vendedor)
                .Include(m => m.Produto)
                .FirstOrDefaultAsync(m => m.Id == chave);

            return meta is null ? null : ParaDto(meta);
        }

        public async Task AdicionarAsync(MetaVendedorDto dto)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var entidade = new Meta();
            Preencher(entidade, dto);

            context.Metas.Add(entidade);
            await SalvarAsync(context);
        }

        public async Task AtualizarAsync(MetaVendedorDto dto)
        {
            if (!int.TryParse(dto.Id, out var chave))
                return;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var entidade = await context.Metas.FindAsync(chave);
            if (entidade is null) return;

            Preencher(entidade, dto);
            await SalvarAsync(context);
        }

        public async Task RemoverAsync(string id)
        {
            if (!int.TryParse(id, out var chave))
                return;

            await using var context = await _contextFactory.CreateDbContextAsync();

            var entidade = await context.Metas.FindAsync(chave);
            if (entidade is not null)
            {
                context.Metas.Remove(entidade);
                await context.SaveChangesAsync();
            }
        }

        // O índice único do banco é a última barreira contra metas duplicadas (ex.: dois cadastros simultâneos).
        private static async Task SalvarAsync(SalesGoalsManagerDbContext context)
        {
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains(IndiceUnicoMeta) == true)
            {
                throw new ValidacaoDadosException(Constantes.MsgMetaVendedorCadastrada);
            }
        }

        private static void Preencher(Meta entidade, MetaVendedorDto dto)
        {
            entidade.VendedorId = int.Parse(dto.Vendedor);
            entidade.ProdutoId = int.Parse(dto.Produto);
            entidade.Periodicidade = dto.Periodicidade;
            entidade.TipoMeta = dto.TipoMeta;
            entidade.ValorMeta = dto.ValorMeta;
        }

        private static MetaVendedorDto ParaDto(Meta meta)
        {
            return new MetaVendedorDto
            {
                Id = meta.Id.ToString(),
                Vendedor = meta.VendedorId.ToString(),
                NomeVendedor = meta.Vendedor?.Nome,
                Produto = meta.ProdutoId.ToString(),
                ProdutoNome = meta.Produto?.NomeProduto,
                Periodicidade = meta.Periodicidade,
                TipoMeta = meta.TipoMeta,
                ValorMeta = meta.ValorMeta
            };
        }
    }
}

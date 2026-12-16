using SalesGoalsManager.Application.Dto;
using SalesGoalsManager.Application.Interfaces;

namespace SalesGoalsManager.Testes.Fakes
{
    // Repositórios em memória: testam as regras da Application sem banco de dados.

    public class MetaRepositorioEmMemoria : IMetaRepositorio
    {
        private int _proximoId = 1;
        public List<MetaVendedorDto> Metas { get; } = new();

        public MetaVendedorDto Incluir(MetaVendedorDto meta) { meta.Id = (_proximoId++).ToString(); Metas.Add(meta); return meta; }

        public Task<List<MetaVendedorDto>> ObterTodasAsync() => Task.FromResult(Metas.ToList());
        public Task<MetaVendedorDto?> ObterPorIdAsync(string? id) => Task.FromResult(Metas.FirstOrDefault(m => m.Id == id));
        public Task AdicionarAsync(MetaVendedorDto meta) { Incluir(meta); return Task.CompletedTask; }
        public Task AtualizarAsync(MetaVendedorDto meta) { Metas.RemoveAll(m => m.Id == meta.Id); Metas.Add(meta); return Task.CompletedTask; }
        public Task RemoverAsync(string id) { Metas.RemoveAll(m => m.Id == id); return Task.CompletedTask; }
    }

    public class ProdutoRepositorioEmMemoria : IProdutoRepositorio
    {
        private int _proximoId = 1;
        public List<ProdutoDto> Produtos { get; } = new();

        public ProdutoDto Incluir(ProdutoDto produto) { produto.Id = (_proximoId++).ToString(); Produtos.Add(produto); return produto; }

        public Task<List<ProdutoDto>> ObterTodosAsync() => Task.FromResult(Produtos.ToList());
        public Task<ProdutoDto?> ObterPorIdAsync(string? id) => Task.FromResult(Produtos.FirstOrDefault(p => p.Id == id));
        public Task AdicionarAsync(ProdutoDto produto) { Incluir(produto); return Task.CompletedTask; }
        public Task AtualizarAsync(ProdutoDto produto) { Produtos.RemoveAll(p => p.Id == produto.Id); Produtos.Add(produto); return Task.CompletedTask; }
        public Task RemoverAsync(string id) { Produtos.RemoveAll(p => p.Id == id); return Task.CompletedTask; }
    }

    public class VendedorRepositorioEmMemoria : IVendedorRepositorio
    {
        private int _proximoId = 1;
        public List<VendedorDto> Vendedores { get; } = new();

        public VendedorDto Incluir(VendedorDto vendedor) { vendedor.Id = (_proximoId++).ToString(); Vendedores.Add(vendedor); return vendedor; }

        public Task<List<VendedorDto>> ObterTodosAsync() => Task.FromResult(Vendedores.ToList());
        public Task<VendedorDto?> ObterPorIdAsync(string? id) => Task.FromResult(Vendedores.FirstOrDefault(v => v.Id == id));
        public Task AdicionarAsync(VendedorDto vendedor) { Incluir(vendedor); return Task.CompletedTask; }
        public Task AtualizarAsync(VendedorDto vendedor) { Vendedores.RemoveAll(v => v.Id == vendedor.Id); Vendedores.Add(vendedor); return Task.CompletedTask; }
        public Task RemoverAsync(string id) { Vendedores.RemoveAll(v => v.Id == id); return Task.CompletedTask; }
    }
}

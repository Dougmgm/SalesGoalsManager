using Microsoft.AspNetCore.Mvc;
using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;

namespace SalesGoalsManager.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly ProdutoConsulta _produtoConsulta;
        private readonly ProdutoCadastro _produtoCadastro;

        public ProdutoController(ProdutoConsulta produtoConsulta, ProdutoCadastro produtoCadastro)
        {
            _produtoConsulta = produtoConsulta;
            _produtoCadastro = produtoCadastro;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            return Ok(await _produtoConsulta.ListarTodosAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var produto = await _produtoConsulta.ObterPorIdAsync(id.ToString());

            return produto is null ? NotFound() : Ok(produto);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] ProdutoDto produto)
        {
            produto.Id = null!; // POST sempre cria: um Id no corpo não pode transformar o cadastro em edição.

            await _produtoCadastro.SalvarAsync(produto);

            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoDto produto)
        {
            if (await _produtoConsulta.ObterPorIdAsync(id.ToString()) is null)
                return NotFound();

            produto.Id = id.ToString();
            await _produtoCadastro.SalvarAsync(produto);

            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            if (await _produtoConsulta.ObterPorIdAsync(id.ToString()) is null)
                return NotFound();

            await _produtoCadastro.ExcluirAsync(id.ToString());

            return Ok();
        }
    }
}

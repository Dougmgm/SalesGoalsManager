using Microsoft.AspNetCore.Mvc;
using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;

namespace SalesGoalsManager.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VendedorController : ControllerBase
    {
        private readonly VendedorConsulta _vendedorConsulta;
        private readonly VendedorCadastro _vendedorCadastro;

        public VendedorController(VendedorConsulta vendedorConsulta, VendedorCadastro vendedorCadastro)
        {
            _vendedorConsulta = vendedorConsulta;
            _vendedorCadastro = vendedorCadastro;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            return Ok(await _vendedorConsulta.ListarTodosAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var vendedor = await _vendedorConsulta.ObterPorIdAsync(id.ToString());

            return vendedor is null ? NotFound() : Ok(vendedor);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] VendedorDto vendedor)
        {
            vendedor.Id = null!; // POST sempre cria: um Id no corpo não pode transformar o cadastro em edição.

            await _vendedorCadastro.SalvarAsync(vendedor);

            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] VendedorDto vendedor)
        {
            if (await _vendedorConsulta.ObterPorIdAsync(id.ToString()) is null)
                return NotFound();

            vendedor.Id = id.ToString();
            await _vendedorCadastro.SalvarAsync(vendedor);

            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            if (await _vendedorConsulta.ObterPorIdAsync(id.ToString()) is null)
                return NotFound();

            await _vendedorCadastro.ExcluirAsync(id.ToString());

            return Ok();
        }
    }
}

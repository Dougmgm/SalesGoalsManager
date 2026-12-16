using Microsoft.AspNetCore.Mvc;
using SalesGoalsManager.Application.Cadastro;
using SalesGoalsManager.Application.Consulta;
using SalesGoalsManager.Application.Dto;

namespace SalesGoalsManager.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MetaController : ControllerBase
    {
        private readonly MetaConsulta _metaConsulta;
        private readonly MetaCadastro _metaCadastro;

        public MetaController(MetaConsulta metaConsulta, MetaCadastro metaCadastro)
        {
            _metaConsulta = metaConsulta;
            _metaCadastro = metaCadastro;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodas([FromQuery] string? busca)
        {
            return Ok(await _metaConsulta.BuscarAsync(busca));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var meta = await _metaConsulta.ObterPorIdAsync(id.ToString());

            return meta is null ? NotFound() : Ok(meta);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] MetaVendedorDto meta)
        {
            meta.Id = null!; // POST sempre cria: um Id no corpo não pode transformar o cadastro em edição.

            await _metaCadastro.SalvarAsync(meta);

            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] MetaVendedorDto meta)
        {
            if (await _metaConsulta.ObterPorIdAsync(id.ToString()) is null)
                return NotFound();

            meta.Id = id.ToString();
            await _metaCadastro.SalvarAsync(meta);

            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            if (await _metaConsulta.ObterPorIdAsync(id.ToString()) is null)
                return NotFound();

            await _metaCadastro.ExcluirAsync(id.ToString());

            return Ok();
        }
    }
}

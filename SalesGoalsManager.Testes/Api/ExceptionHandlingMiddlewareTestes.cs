using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using SalesGoalsManager.Api.Middlewares;
using SalesGoalsManager.Domain.Exceptions;
using System.Text.Json;

namespace SalesGoalsManager.Testes.Api
{
    public class ExceptionHandlingMiddlewareTestes
    {
        private static async Task<(HttpContext Contexto, ProblemDetails? Problema)> Executar(RequestDelegate proximo)
        {
            var contexto = new DefaultHttpContext();
            contexto.Response.Body = new MemoryStream();

            var middleware = new ExceptionHandlingMiddleware(proximo, NullLogger<ExceptionHandlingMiddleware>.Instance);
            await middleware.InvokeAsync(contexto);

            contexto.Response.Body.Position = 0;
            var problema = contexto.Response.Body.Length == 0
                ? null
                : await JsonSerializer.DeserializeAsync<ProblemDetails>(contexto.Response.Body, new JsonSerializerOptions(JsonSerializerDefaults.Web));

            return (contexto, problema);
        }

        [Fact]
        public async Task ValidacaoDadosException_Deve_Retornar_400_Com_A_Mensagem_Da_Regra()
        {
            var (contexto, problema) = await Executar(_ => throw new ValidacaoDadosException("Vendedor não preenchido"));

            Assert.Equal(StatusCodes.Status400BadRequest, contexto.Response.StatusCode);
            Assert.StartsWith("application/problem+json", contexto.Response.ContentType);
            Assert.Equal("Vendedor não preenchido", problema!.Detail);
        }

        [Fact]
        public async Task Excecao_Inesperada_Deve_Retornar_500_Sem_Expor_Detalhes()
        {
            var (contexto, problema) = await Executar(_ => throw new InvalidOperationException("senha do banco: 123"));

            Assert.Equal(StatusCodes.Status500InternalServerError, contexto.Response.StatusCode);
            Assert.DoesNotContain("senha", problema!.Detail);
        }

        [Fact]
        public async Task Sem_Excecao_Nao_Deve_Alterar_A_Resposta()
        {
            var (contexto, problema) = await Executar(_ => Task.CompletedTask);

            Assert.Equal(StatusCodes.Status200OK, contexto.Response.StatusCode);
            Assert.Null(problema);
        }
    }
}

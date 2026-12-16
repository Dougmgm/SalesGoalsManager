using Microsoft.AspNetCore.Mvc;
using SalesGoalsManager.Domain.Exceptions;
using System.Net;

namespace SalesGoalsManager.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidacaoDadosException ex)
            {
                await EscreverResposta(context, HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado ao processar a requisição {Path}", context.Request.Path);
                await EscreverResposta(context, HttpStatusCode.InternalServerError, "Ocorreu um erro interno. Tente novamente mais tarde.");
            }
        }

        private static async Task EscreverResposta(HttpContext context, HttpStatusCode statusCode, string mensagem)
        {
            var problemDetails = new ProblemDetails
            {
                Status = (int)statusCode,
                Title = statusCode == HttpStatusCode.BadRequest ? "Erro de validação" : "Erro interno",
                Detail = mensagem
            };

            context.Response.StatusCode = (int)statusCode;

            // WriteAsJsonAsync sobrescreveria o content type para application/json.
            await context.Response.WriteAsJsonAsync(problemDetails, (System.Text.Json.JsonSerializerOptions?)null, "application/problem+json");
        }
    }
}

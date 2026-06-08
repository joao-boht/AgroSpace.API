using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using AgroSpace.API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AgroSpace.API.Middleware
{
    
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next,
                                           ILogger<ExceptionHandlingMiddleware> logger)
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
            catch (RecursoNaoEncontradoException ex)
            {
                _logger.LogWarning("Recurso nao encontrado: {Mensagem}", ex.Message);
                await EscreverRespostaAsync(context, ex.CodigoHttp, "RECURSO_NAO_ENCONTRADO", ex.Message);
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning("Erro de validacao: {Mensagem}", ex.Message);
                await EscreverRespostaAsync(context, ex.CodigoHttp, "ERRO_VALIDACAO", ex.Message);
            }
            catch (AutenticacaoException ex)
            {
                _logger.LogWarning("Falha de autenticacao: {Mensagem}", ex.Message);
                await EscreverRespostaAsync(context, ex.CodigoHttp, "FALHA_AUTENTICACAO", ex.Message);
            }
            catch (ConflitoException ex)
            {
                _logger.LogWarning("Conflito de dados: {Mensagem}", ex.Message);
                await EscreverRespostaAsync(context, ex.CodigoHttp, "CONFLITO", ex.Message);
            }
            catch (AgroSpaceException ex)
            {
                _logger.LogError(ex, "Erro de dominio: {Mensagem}", ex.Message);
                await EscreverRespostaAsync(context, ex.CodigoHttp, "ERRO_DOMINIO", ex.Message);
            }
            
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Erro de persistencia no banco: {Mensagem}", ex.Message);
                await EscreverRespostaAsync(context, 500, "ERRO_BANCO_DADOS",
                    "Erro ao salvar dados no banco. Tente novamente.");
            }
          
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Erro de formato: {Mensagem}", ex.Message);
                await EscreverRespostaAsync(context, 400, "FORMATO_INVALIDO",
                    "Um dos campos enviados tem formato invalido: " + ex.Message);
            }
           
            catch (TimeoutException ex)
            {
                _logger.LogError(ex, "Timeout em operacao externa");
                await EscreverRespostaAsync(context, 504, "TIMEOUT",
                    "A operacao demorou mais que o esperado. Tente novamente.");
            }
            
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro nao tratado: {Mensagem}", ex.Message);
                await EscreverRespostaAsync(context, 500, "ERRO_INTERNO",
                    "Erro interno no servidor. A equipe foi notificada.");
            }
        }

        private static async Task EscreverRespostaAsync(HttpContext context, int codigoHttp,
                                                        string codigoErro, string mensagem)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = codigoHttp;

            var resposta = new
            {
                sucesso = false,
                codigo = codigoErro,
                mensagem,
                timestamp = DateTime.UtcNow
            };

            string json = JsonSerializer.Serialize(resposta);
            await context.Response.WriteAsync(json);
        }
    }
}

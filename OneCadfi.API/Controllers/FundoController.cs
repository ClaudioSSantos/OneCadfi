using Microsoft.AspNetCore.Mvc;
using OneCadfi.Common.Utilities;
using OneCadfi.DTOs.VOs.Presentation;
using OneCadfi.Services.Interfaces.GetOne;

namespace OneCadfi.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class FundoController(
        IFundoGetOneService fundoGetOneService,
        ILogger<CadfiController> logger)
        : Controller
    {
        private readonly IFundoGetOneService fundoGetOneService = fundoGetOneService;
        private readonly ILogger<CadfiController> logger = logger;

        /// <summary>
        /// Retornar o registro atual (corrente) do Fundo
        /// </summary>
        [HttpGet("[action]/{cnpjFundo}")]
        public async Task<ActionResult<CadfiStatusVO>> GetFundoPorCnpjAsync(string cnpjFundo)
        {
            var traceId = Guid.NewGuid().ToString();
            logger.LogInformation("Iniciando localização do fundo. TraceId: {TraceId} {cnpjFundo}", traceId, cnpjFundo);

            try
            {
                if (cnpjFundo.Length == 14 && !cnpjFundo.IsCnpj())
                {
                    logger.LogInformation("CNPJ inválido. TraceId: {TraceId} {cnpjFundo}", traceId, cnpjFundo);
                    return BadRequest(new { erro = $"CNPJ inválido {cnpjFundo}" });
                }

                var result = await fundoGetOneService.GetRegistroPorCnpjAsync(cnpjFundo, traceId);

                if (result == null)
                {
                    logger.LogInformation("Fundo não localizado. TraceId: {TraceId} {cnpjFundo}", traceId, cnpjFundo);
                    return BadRequest(new { erro = $"Fundo não localizado {cnpjFundo}" });
                }
                return Ok(result);
            }

            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao localizar fundo. TraceId: {TraceId} {cnpjFundo}", traceId, cnpjFundo);
                return StatusCode(500, $"Erro interno ao buscar registro atual: {ex.Message}");
            }
        }
    }
}

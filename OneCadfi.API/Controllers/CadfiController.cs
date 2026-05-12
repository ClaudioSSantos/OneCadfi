using Microsoft.AspNetCore.Mvc;
using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Presentation;
using OneCadfi.Services.Interfaces.GetOne;
using OneCadfi.Services.Interfaces.Import;

namespace OneCadfi.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CadfiController(
        ICadfiGetOneService cadfiGetOneService,
        ICadfiImportService cadfiImportService,
        ILogger<CadfiController> logger)
        : Controller
    {
        private readonly ICadfiGetOneService cadfiGetOneService = cadfiGetOneService;
        private readonly ICadfiImportService cadfiImportService = cadfiImportService;
        private readonly ILogger<CadfiController> logger = logger;

        /// <summary>
        /// Inicia o processo de importação dos dados da CVM.
        /// </summary>
        [HttpPost("[action]")]
        public async Task<ActionResult<CadfiVO>> Importar()
        {
            var traceId = Guid.NewGuid().ToString();
            logger.LogInformation("Iniciando importação CADFI da CVM. TraceId: {TraceId}", traceId);
            try
            {
                var response = await cadfiImportService.ImportarDaCvmAsync(traceId);
                logger.LogInformation("Importação concluída com sucesso. TraceId: {TraceId}", traceId);
                if (response == null)
                {
                    logger.LogWarning("Importação CADFI retornou nulo. TraceId: {TraceId}", traceId);
                    return BadRequest("Não foi possível iniciar o processo de importação.");
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao importar CADFI da CVM. TraceId: {TraceId}", traceId);
                return StatusCode(500, $"Erro interno ao importar: {ex.Message}");
            }
        }

        /// <summary>
        /// Retornar o status atual do serviço de CADFI
        /// </summary>
        [HttpGet("[action]")]
        public async Task<ActionResult<CadfiStatusVO>> GetStatusAsync()
        {
            try
            {
                var response = await cadfiGetOneService.GetStatusAsync();
                if (response == null)
                {
                    return BadRequest("Não foi possível obter o status do serviço.");
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno ao buscar status do serviço: {ex.Message}");
            }
        }

        /// <summary>
        /// Retornar o registro atual (corrente) do serviço de CADFI
        /// </summary>
        [HttpGet("[action]")]
        public async Task<ActionResult<CadfiStatusVO>> GetAtualAsync()
        {
            try
            {
                var response = await cadfiGetOneService.GetAtualAsync();
                if (response == null)
                {
                    return BadRequest("Não foi possível obter o registro atual.");
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno ao buscar registro atual: {ex.Message}");
            }
        }
    }
}

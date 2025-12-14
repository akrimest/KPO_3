using Microsoft.AspNetCore.Mvc;
using ApiGateway.Services;
using System.ComponentModel.DataAnnotations;

namespace ApiGateway.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GatewayController : ControllerBase
    {
        private readonly IGatewayService _gatewayService;
        private readonly ILogger<GatewayController> _logger;

        public GatewayController(IGatewayService gatewayService, ILogger<GatewayController> logger)
        {
            _gatewayService = gatewayService;
            _logger = logger;
        }

        public class SubmitWorkRequest
        {
            [Required]
            [FromForm(Name = "studentName")]
            public string StudentName { get; set; } = null!;

            [Required]
            [FromForm(Name = "assignmentId")]
            public int AssignmentId { get; set; }

            [Required]
            [FromForm(Name = "file")]
            public IFormFile File { get; set; } = null!;
        }

        [HttpPost("submissions")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(SubmissionAnalysisDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<SubmissionAnalysisDto>> SubmitWork([FromForm] SubmitWorkRequest request)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "Файл не был загружен или пустой." });
            }

            if (file.Length > 50L * 1024 * 1024)
            {
                return BadRequest(new { error = "Файл превышает максимальный размер 50MB." });
            }

            if (string.IsNullOrWhiteSpace(request.StudentName))
            {
                return BadRequest(new { error = "Имя студента обязательно." });
            }

            if (request.AssignmentId <= 0)
            {
                return BadRequest(new { error = "Некорректный идентификатор задания." });
            }

            try
            {
                var result = await _gatewayService.SubmitWorkAsync(file, request.StudentName, request.AssignmentId);
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Сервисы хранения или анализа недоступны");
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "Внутренние сервисы недоступны." });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Ошибка бизнес-логики при отправке работы");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Неожиданная ошибка при отправке работы");
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpGet("submissions/{submissionId}/report")]
        [ProducesResponseType(typeof(AnalysisReportDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AnalysisReportDto>> GetSubmissionReport(int submissionId)
        {
            if (submissionId <= 0)
            {
                return BadRequest(new { error = "Некорректный идентификатор submission." });
            }

            try
            {
                var report = await _gatewayService.GetSubmissionReportAsync(submissionId);
                return Ok(report);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "Сервис анализа файлов недоступен." });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = $"Отчет для submissionId {submissionId} не найден." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении отчета по submission");
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpGet("assignments/{assignmentId}/reports")]
        [ProducesResponseType(typeof(AssignmentAnalyticsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AssignmentAnalyticsDto>> GetAssignmentReports(int assignmentId)
        {
            if (assignmentId <= 0)
            {
                return BadRequest(new { error = "Некорректный идентификатор задания." });
            }

            try
            {
                var analytics = await _gatewayService.GetAssignmentAnalyticsAsync(assignmentId);
                return Ok(analytics);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "Сервис анализа файлов недоступен." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении отчетов по заданию");
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }
    }
}

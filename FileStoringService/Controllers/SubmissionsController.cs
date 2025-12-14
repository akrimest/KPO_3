using Microsoft.AspNetCore.Mvc;
using FileStoringService.Services;
using FileStoringService.Models;

namespace FileStoringService.Controllers
{
    [ApiController]
    [Route("api/submissions")]
    public class SubmissionsController : ControllerBase
    {
        private readonly IFileStoringService _fileService;
        private readonly ILogger<SubmissionsController> _logger;

        public SubmissionsController(IFileStoringService fileService, ILogger<SubmissionsController> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        public class CreateSubmissionRequest
        {
            public string StudentName { get; set; } = string.Empty;
            public int AssignmentId { get; set; }
            public int FileId { get; set; }
        }

        [HttpPost]
        [ProducesResponseType(typeof(Submission), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Submission>> CreateSubmission([FromBody] CreateSubmissionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.StudentName))
                return BadRequest(new { error = "Имя студента не может быть пустым" });

            if (request.AssignmentId <= 0)
                return BadRequest(new { error = "AssignmentId должен быть положительным" });

            if (request.FileId <= 0)
                return BadRequest(new { error = "FileId должен быть положительным" });

            try
            {
                var submission = await _fileService.CreateSubmissionAsync(
                    request.StudentName,
                    request.AssignmentId,
                    request.FileId);

                return Ok(submission);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError(ex, "Файл не найден при создании подачи");
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании подачи");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }

        [HttpGet("{submissionId}")]
        [ProducesResponseType(typeof(Submission), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Submission>> GetSubmission(int submissionId)
        {
            try
            {
                var submission = await _fileService.GetSubmissionAsync(submissionId);
                return Ok(submission);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = $"Подача с ID {submissionId} не найдена" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении подачи");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }

        [HttpGet("assignment/{assignmentId}")]
        [ProducesResponseType(typeof(List<Submission>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<Submission>>> GetAssignmentSubmissions(int assignmentId)
        {
            try
            {
                var submissions = await _fileService.GetAssignmentSubmissionsAsync(assignmentId);
                return Ok(submissions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении подач задания");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }
    }
}

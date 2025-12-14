using Microsoft.AspNetCore.Mvc;
using FileStoringService.Services;
using FileStoringService.Models;
using System.ComponentModel.DataAnnotations;

namespace FileStoringService.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FilesController : ControllerBase
    {
        private readonly IFileStoringService _fileService;
        private readonly ILogger<FilesController> _logger;

        public FilesController(IFileStoringService fileService, ILogger<FilesController> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        public class UploadFileRequest
        {
            [Required]
            [FromForm(Name = "file")]
            public IFormFile File { get; set; } = null!;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(FileMetadata), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<FileMetadata>> UploadFile([FromForm] UploadFileRequest request)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Файл не выбран" });

            if (file.Length > 50 * 1024 * 1024)
                return BadRequest(new { error = "Файл слишком большой (максимум 50MB)" });

            try
            {
                var metadata = await _fileService.UploadFileAsync(file);
                return Ok(metadata);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке файла");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }

        [HttpGet("{fileId}/content")]
        public async Task<IActionResult> GetFileContent(int fileId)
        {
            try
            {
                var content = await _fileService.GetFileContentAsync(fileId);
                var metadata = await _fileService.GetFileMetadataAsync(fileId);

                return File(content, "application/octet-stream", metadata.FileName);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = $"Файл с ID {fileId} не найден" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении содержимого файла");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }

        [HttpGet("{fileId}/metadata")]
        public async Task<ActionResult<FileMetadata>> GetFileMetadata(int fileId)
        {
            try
            {
                var metadata = await _fileService.GetFileMetadataAsync(fileId);
                return Ok(metadata);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = $"Файл с ID {fileId} не найден" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении метаданных файла");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }
    }
}

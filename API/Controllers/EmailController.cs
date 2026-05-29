using Microsoft.AspNetCore.Mvc;
using SmartEmailGeneratorApi.Application.DTOs;
using SmartEmailGeneratorApi.Application.Interfaces;

namespace SmartEmailGeneratorApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmailController : ControllerBase
{
    private readonly IEmailService _emailService;
    private readonly ILogger<EmailController> _logger;

    public EmailController(IEmailService emailService, ILogger<EmailController> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<GenerateEmailResponse>> GenerateEmail([FromBody] GenerateEmailRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _emailService.GenerateEmailAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating email");
            throw;
        }
    }

    [HttpGet("history")]
    public async Task<ActionResult<EmailHistoryListResponse>> GetHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _emailService.GetEmailHistoryAsync(page, pageSize, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching email history");
            throw;
        }
    }

    [HttpGet("history/{id}")]
    public async Task<ActionResult<GenerateEmailResponse>> GetHistoryById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _emailService.GetEmailByIdAsync(id, cancellationToken);
            if (response == null) return NotFound();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching email history item {Id}", id);
            throw;
        }
    }
}

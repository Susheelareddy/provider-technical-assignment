using Microsoft.AspNetCore.Mvc;
using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Application.Services;

namespace SusheelaAssessment.Web.Controllers;

/// <summary>
/// API Controller for Provider endpoints (JSON responses)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProvidersController : ControllerBase
{
    private readonly IProviderService _providerService;
    private readonly ILogger<ProvidersController> _logger;

    public ProvidersController(IProviderService providerService, ILogger<ProvidersController> logger)
    {
        _providerService = providerService;
        _logger = logger;
    }

    /// <summary>
    /// GET: /api/providers
    /// Get all providers
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProviderDto>>> GetAll()
    {
        try
        {
            var providers = await _providerService.GetAllProvidersAsync();
            return Ok(providers);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving providers: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET: /api/providers/active
    /// Get all active providers
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ProviderDto>>> GetActive()
    {
        try
        {
            var providers = await _providerService.GetActiveProvidersAsync();
            return Ok(providers);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving active providers: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET: /api/providers/5
    /// Get provider by id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProviderDto>> GetById(int id)
    {
        try
        {
            var provider = await _providerService.GetProviderByIdAsync(id);
            if (provider == null)
                return NotFound();
            return Ok(provider);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving provider: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// POST: /api/providers
    /// Create new provider
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ProviderDto>> Create([FromBody] CreateProviderDto dto)
    {
        try
        {
            var provider = await _providerService.CreateProviderAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = provider.ProviderId }, provider);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating provider: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// PUT: /api/providers/5
    /// Update provider
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProviderDto dto)
    {
        try
        {
            await _providerService.UpdateProviderAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating provider: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// DELETE: /api/providers/5
    /// Delete provider
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _providerService.DeleteProviderAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting provider: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }
}

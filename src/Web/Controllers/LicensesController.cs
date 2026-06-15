using Microsoft.AspNetCore.Mvc;
using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Application.Services;

namespace SusheelaAssessment.Web.Controllers;

/// <summary>
/// API Controller for License endpoints (JSON responses)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class LicensesController : ControllerBase
{
    private readonly ILicenseService _licenseService;
    private readonly ILogger<LicensesController> _logger;

    public LicensesController(ILicenseService licenseService, ILogger<LicensesController> logger)
    {
        _licenseService = licenseService;
        _logger = logger;
    }

    /// <summary>
    /// GET: /api/licenses
    /// Get all licenses
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LicenseDto>>> GetAll()
    {
        try
        {
            var licenses = await _licenseService.GetAllLicensesAsync();
            return Ok(licenses);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving licenses: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET: /api/licenses/active
    /// Get all active licenses
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<LicenseDto>>> GetActive()
    {
        try
        {
            var licenses = await _licenseService.GetActiveLicensesAsync();
            return Ok(licenses);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving active licenses: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET: /api/licenses/expired
    /// Get all expired licenses
    /// </summary>
    [HttpGet("expired")]
    public async Task<ActionResult<IEnumerable<LicenseDto>>> GetExpired()
    {
        try
        {
            var licenses = await _licenseService.GetExpiredLicensesAsync();
            return Ok(licenses);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving expired licenses: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET: /api/licenses/provider/5
    /// Get licenses by provider id
    /// </summary>
    [HttpGet("provider/{providerId}")]
    public async Task<ActionResult<IEnumerable<LicenseDto>>> GetByProviderId(int providerId)
    {
        try
        {
            var licenses = await _licenseService.GetLicensesByProviderIdAsync(providerId);
            return Ok(licenses);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving licenses: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET: /api/licenses/5
    /// Get license by id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<LicenseDto>> GetById(int id)
    {
        try
        {
            var license = await _licenseService.GetLicenseByIdAsync(id);
            if (license == null)
                return NotFound();
            return Ok(license);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving license: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// POST: /api/licenses
    /// Create new license
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<LicenseDto>> Create([FromBody] CreateLicenseDto dto)
    {
        try
        {
            var license = await _licenseService.CreateLicenseAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = license.LicenseId }, license);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating license: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// PUT: /api/licenses/5
    /// Update license
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLicenseDto dto)
    {
        try
        {
            await _licenseService.UpdateLicenseAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating license: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// DELETE: /api/licenses/5
    /// Delete license
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _licenseService.DeleteLicenseAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting license: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }
}

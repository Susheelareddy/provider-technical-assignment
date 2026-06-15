using Microsoft.AspNetCore.Mvc;
using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Application.Services;

namespace SusheelaAssessment.Web.Controllers;

/// <summary>
/// MVC Controller for License CRUD operations
/// </summary>
public class LicenseController : Controller
{
    private readonly ILicenseService _licenseService;
    private readonly IProviderService _providerService;
    private readonly ILogger<LicenseController> _logger;

    public LicenseController(ILicenseService licenseService, IProviderService providerService, ILogger<LicenseController> logger)
    {
        _licenseService = licenseService;
        _providerService = providerService;
        _logger = logger;
    }

    // GET: License
    public async Task<IActionResult> Index()
    {
        try
        {
            var licenses = await _licenseService.GetAllLicensesAsync();
            return View(licenses);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving licenses: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // GET: License/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var license = await _licenseService.GetLicenseByIdAsync(id);
            if (license == null)
                return NotFound();
            return View(license);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving license: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // GET: License/Create
    public async Task<IActionResult> Create(int? providerId)
    {
        try
        {
            var providers = await _providerService.GetAllProvidersAsync();
            ViewBag.Providers = providers;
            
            var dto = new CreateLicenseDto();
            if (providerId.HasValue)
                dto.ProviderId = providerId.Value;
            
            return View(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error loading create form: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // POST: License/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateLicenseDto dto)
    {
        try
        {
            if (ModelState.IsValid)
            {
                await _licenseService.CreateLicenseAsync(dto);
                return RedirectToAction(nameof(Index));
            }
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating license: {ex.Message}");
            ModelState.AddModelError("", "Error creating license");
        }

        var providers = await _providerService.GetAllProvidersAsync();
        ViewBag.Providers = providers;
        return View(dto);
    }

    // GET: License/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var license = await _licenseService.GetLicenseByIdAsync(id);
            if (license == null)
                return NotFound();

            var dto = new UpdateLicenseDto
            {
                LicenseNumber = license.LicenseNumber,
                LicenseStatus = license.LicenseStatus,
                ExpirationDate = license.ExpirationDate
            };
            return View(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving license for edit: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // POST: License/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateLicenseDto dto)
    {
        try
        {
            if (ModelState.IsValid)
            {
                await _licenseService.UpdateLicenseAsync(id, dto);
                return RedirectToAction(nameof(Index));
            }
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating license: {ex.Message}");
            ModelState.AddModelError("", "Error updating license");
        }
        return View(dto);
    }

    // GET: License/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var license = await _licenseService.GetLicenseByIdAsync(id);
            if (license == null)
                return NotFound();
            return View(license);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving license for delete: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // POST: License/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _licenseService.DeleteLicenseAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting license: {ex.Message}");
            return RedirectToAction("Error");
        }
    }
}

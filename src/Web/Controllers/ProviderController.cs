using Microsoft.AspNetCore.Mvc;
using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Application.Services;

namespace SusheelaAssessment.Web.Controllers;

/// <summary>
/// MVC Controller for Provider CRUD operations
/// </summary>
public class ProviderController : Controller
{
    private readonly IProviderService _providerService;
    private readonly ILogger<ProviderController> _logger;

    public ProviderController(IProviderService providerService, ILogger<ProviderController> logger)
    {
        _providerService = providerService;
        _logger = logger;
    }

    // GET: Provider
    public async Task<IActionResult> Index()
    {
        try
        {
            var providers = await _providerService.GetAllProvidersAsync();
            return View(providers);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving providers: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // GET: Provider/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var provider = await _providerService.GetProviderByIdAsync(id);
            if (provider == null)
                return NotFound();
            return View(provider);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving provider: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // GET: Provider/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Provider/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProviderDto dto)
    {
        try
        {
            if (ModelState.IsValid)
            {
                await _providerService.CreateProviderAsync(dto);
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating provider: {ex.Message}");
            ModelState.AddModelError("", "Error creating provider");
        }
        return View(dto);
    }

    // GET: Provider/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var provider = await _providerService.GetProviderByIdAsync(id);
            if (provider == null)
                return NotFound();

            var dto = new UpdateProviderDto
            {
                ProviderName = provider.ProviderName,
                County = provider.County,
                Status = provider.Status
            };
            return View(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving provider for edit: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // POST: Provider/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProviderDto dto)
    {
        try
        {
            if (ModelState.IsValid)
            {
                await _providerService.UpdateProviderAsync(id, dto);
                return RedirectToAction(nameof(Index));
            }
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating provider: {ex.Message}");
            ModelState.AddModelError("", "Error updating provider");
        }
        return View(dto);
    }

    // GET: Provider/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var provider = await _providerService.GetProviderByIdAsync(id);
            if (provider == null)
                return NotFound();
            return View(provider);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving provider for delete: {ex.Message}");
            return RedirectToAction("Error");
        }
    }

    // POST: Provider/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _providerService.DeleteProviderAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting provider: {ex.Message}");
            return RedirectToAction("Error");
        }
    }
}

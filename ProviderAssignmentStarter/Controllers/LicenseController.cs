using Microsoft.AspNetCore.Mvc;
using ProviderAssignmentStarter.Models;
using ProviderAssignmentStarter.Services;

namespace ProviderAssignmentStarter.Controllers
{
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
                var licenses = await _licenseService.GetAllAsync();
                return View(licenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving licenses");
                return BadRequest("Error retrieving licenses");
            }
        }

        // GET: License/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var license = await _licenseService.GetByIdWithProviderAsync(id.Value);
                if (license == null)
                    return NotFound();

                return View(license);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving license details");
                return BadRequest("Error retrieving license details");
            }
        }

        // GET: License/Create
        public async Task<IActionResult> Create(int? providerId = null)
        {
            try
            {
                var providers = await _providerService.GetAllActiveAsync();
                ViewBag.Providers = providers;
                ViewBag.SelectedProviderId = providerId;
                
                var license = new License();
                if (providerId.HasValue)
                {
                    license.ProviderId = providerId.Value;
                }
                
                return View(license);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create page");
                return BadRequest("Error loading create page");
            }
        }

        // POST: License/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LicenseId,ProviderId,LicenseNumber,LicenseStatus,ExpirationDate")] License license)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _licenseService.CreateAsync(license);
                    TempData["SuccessMessage"] = "License created successfully!";
                    
                    // If coming from provider details modal, redirect back there
                    if (license.ProviderId > 0)
                        return RedirectToAction("Details", "Provider", new { id = license.ProviderId });
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating license");
                    ModelState.AddModelError("", ex.Message);
                }
            }
            
            // If validation errors and coming from provider modal, return Details view with modal open
            if (license.ProviderId > 0 && !ModelState.IsValid)
            {
                try
                {
                    var provider = await _providerService.GetByIdWithLicensesAsync(license.ProviderId);
                    if (provider == null)
                        return NotFound();

                    var providers = await _providerService.GetAllActiveAsync();
                    ViewBag.Providers = providers;
                    ViewBag.ShowModalWithErrors = true;
                    ViewBag.InvalidLicense = license;
                    
                    return View("../Provider/Details", provider);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading provider details");
                    return BadRequest("Error loading provider details");
                }
            }
            
            var allProviders = await _providerService.GetAllActiveAsync();
            ViewBag.Providers = allProviders;
            return View(license);
        }

        // GET: License/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var license = await _licenseService.GetByIdAsync(id.Value);
                if (license == null)
                    return NotFound();

                var providers = await _providerService.GetAllActiveAsync();
                ViewBag.Providers = providers;
                return View(license);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving license for edit");
                return BadRequest("Error retrieving license");
            }
        }

        // POST: License/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LicenseId,ProviderId,LicenseNumber,LicenseStatus,ExpirationDate")] License license)
        {
            if (id != license.LicenseId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _licenseService.UpdateAsync(license);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating license");
                    ModelState.AddModelError("", "Error updating license: " + ex.Message);
                }
            }
            
            var providers = await _providerService.GetAllActiveAsync();
            ViewBag.Providers = providers;
            return View(license);
        }

        // GET: License/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var license = await _licenseService.GetByIdWithProviderAsync(id.Value);
                if (license == null)
                    return NotFound();

                return View(license);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving license for delete");
                return BadRequest("Error retrieving license");
            }
        }

        // POST: License/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _licenseService.SoftDeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting license");
                return BadRequest("Error deleting license: " + ex.Message);
            }
        }
    }
}

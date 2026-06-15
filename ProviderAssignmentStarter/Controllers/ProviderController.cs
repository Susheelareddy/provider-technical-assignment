using Microsoft.AspNetCore.Mvc;
using ProviderAssignmentStarter.Models;
using ProviderAssignmentStarter.Services;

namespace ProviderAssignmentStarter.Controllers
{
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
                var providers = await _providerService.GetAllActiveAsync();
                return View(providers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving providers");
                return BadRequest("Error retrieving providers");
            }
        }

        // GET: Provider/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var provider = await _providerService.GetByIdWithLicensesAsync(id.Value);
                if (provider == null)
                    return NotFound();

                // Load providers for the modal form
                var providers = await _providerService.GetAllActiveAsync();
                ViewBag.Providers = providers;

                return View(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving provider details");
                return BadRequest("Error retrieving provider details");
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
        public async Task<IActionResult> Create([Bind("ProviderId,ProviderName,County,Status")] Provider provider)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _providerService.CreateAsync(provider);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating provider");
                    ModelState.AddModelError("", "Error creating provider: " + ex.Message);
                }
            }
            return View(provider);
        }

        // GET: Provider/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var provider = await _providerService.GetByIdAsync(id.Value);
                if (provider == null)
                    return NotFound();

                return View(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving provider for edit");
                return BadRequest("Error retrieving provider");
            }
        }

        // POST: Provider/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProviderId,ProviderName,County,Status")] Provider provider)
        {
            if (id != provider.ProviderId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _providerService.UpdateAsync(provider);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating provider");
                    ModelState.AddModelError("", "Error updating provider: " + ex.Message);
                }
            }
            return View(provider);
        }

        // GET: Provider/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var provider = await _providerService.GetByIdAsync(id.Value);
                if (provider == null)
                    return NotFound();

                return View(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving provider for delete");
                return BadRequest("Error retrieving provider");
            }
        }

        // POST: Provider/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _providerService.SoftDeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting provider");
                return BadRequest("Error deleting provider: " + ex.Message);
            }
        }
    }
}

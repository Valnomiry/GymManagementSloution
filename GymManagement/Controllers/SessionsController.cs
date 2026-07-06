using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            this._sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _sessionService.GetAllSessionAsync(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Categories = new SelectList(await _sessionService.GetAllCategoriesForDropDownAsync(ct), "Id", "CategoryName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(model, ct);
                if (result.success)
                {
                    TempData["SuccessMessage"] = "Session created succesfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMessage"] = result.error;
                    ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainersForDropDownAsync(ct), "Id", "Name");
                    ViewBag.Categories = new SelectList(await _sessionService.GetAllCategoriesForDropDownAsync(ct), "Id", "CategoryName");
                }


            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (result.success)
                return View(result.Value);

            TempData["ErrorMessage"] = result.error;
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var result = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (result.success)
            {
                ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainersForDropDownAsync(ct), "Id", "Name");
                return View(result.Value);
            }
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.UpdateSessionAsync(id, model, ct);
                if (result.success)
                {
                    TempData["SuccessMessage"] = "Session updated succesfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMessage"] = result.error;
                    ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainersForDropDownAsync(ct), "Id", "Name");
                }


            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (result.success)
            {
                return View(result.Value);
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (result.success)
            {
                TempData["SuccessMessage"] = "Session deleted succesfully.";
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
            }
            return RedirectToAction("Index");
        }
    }
}

using GymManagement.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        private readonly GymDbContext _context = new GymDbContext();
        public async Task<IActionResult> Index()
        {
           var plans= await _context.Plans.ToListAsync();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await _context.Plans.SingleOrDefaultAsync(p=>p.Id==id);
            if (plan == null) return RedirectToAction(nameof(Index));
            return View(plan);
        }
    }
}

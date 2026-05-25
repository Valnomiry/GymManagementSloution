using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.DbContexts;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.Repositories.Clasess
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;
        public PlanRepository(GymDbContext gymDbContext)
        {
            _context = gymDbContext;
        }
        public async Task<int> AddAsync(Plan plane, CancellationToken ct = default)
        {
           _context.Plans.Remove(plane);
            return await _context.SaveChangesAsync();
        }

        public Task<int> DeleteAsync(Plan plane, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
       => tracking? await _context.Plans.ToListAsync(ct):await _context.Plans.AsNoTracking().ToListAsync();
      

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
      => await _context.Plans.FirstOrDefaultAsync(p => p.Id == id, ct);


        public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            _context.Plans.Update(plan);
            return await _context.SaveChangesAsync();
        }
    }
}

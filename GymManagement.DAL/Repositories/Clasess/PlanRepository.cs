using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.DbContexts;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.Repositories.Clasess
{
    public class PlanRepository :GenericRepository<Plan>, IPlanRepository
    {
        //private readonly GymDbContext _context;
        public PlanRepository(GymDbContext gymDbContext) :base(gymDbContext)
        {
            //_context = gymDbContext;
        }

        public Task<Plan> GetAllWitnMemberAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }
      
    }
}

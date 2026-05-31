using GymManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositories.Interfaces
{
    public interface IPlanRepository:IGenericRepository<Plan>
    {
        //Task<IEnumerable<Plan>> GetAllAsync(bool tracking=false,CancellationToken ct=default);
        //Task<Plan?> GetByIdAsync(int id,CancellationToken ct=default);
        //Task<int> AddAsync(Plan plane,CancellationToken ct=default);
        //Task<int> UpdateAsync(Plan plane,CancellationToken ct=default);
        //Task<int> DeleteAsync(Plan plane,CancellationToken ct=default);
        Task<Plan> GetAllWitnMemberAsync(CancellationToken ct);
    }
}

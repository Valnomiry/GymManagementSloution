using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategoryAsync(CancellationToken ct);
        Task<int> GetCountOfBookedSlotsAsync(int sessionId, CancellationToken ct);
        Task<Session?> GetSessionByIdWithTrainerAndCategoryAsync(int sessionId,CancellationToken ct=default);
    }
}

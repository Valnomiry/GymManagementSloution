using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Analytic;
using GymManagement.DAL.Models;

namespace GymManagement.BLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<AnalyticsViewModel> GetDataAsync(CancellationToken ct)
        {

            var upcomingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(s => s.StartDate > DateTime.Now, ct);
            var ongoingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(s => s.StartDate <= DateTime.Now && s.EndDate > DateTime.Now, ct);
            var completedSessions = await _unitOfWork.GetRepository<Session>().CountAsync(s => s.EndDate <= DateTime.Now, ct);

            var totalMembers = await _unitOfWork.GetRepository<Member>().CountAsync(ct: ct);
            var totalTrainers = await _unitOfWork.GetRepository<Trainer>().CountAsync(ct: ct);
            var totalActiveMembers = await _unitOfWork.GetRepository<MemberShip>().CountAsync( ct:ct);

            return new AnalyticsViewModel
            {
                TotalMembers = totalMembers,
                TotalTrainers = totalTrainers,
                ActiveMember = totalActiveMembers,
                UpcomingSession = upcomingSessions,
                OngoingSession = ongoingSessions,
                CompletedSession = completedSessions
            };
        }
    }
}

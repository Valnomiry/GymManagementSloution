using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Members;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _MemberRepository;

        public MemberService(IGenericRepository<Member> MemberRepository)
        {
            _MemberRepository = MemberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members =await _MemberRepository.GetAllAsync(ct: ct);

            var membersViewModels = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Phone = m.Phone,
                Photo = m.Photo,
                Email = m.Email,
                Gender = m.Gender.ToString()
            }
            ).ToList();
            return membersViewModels;
        }

        public Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
        public Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct)
        {
            throw new NotImplementedException();

        }

        public Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int memberId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateMemberAsync(int memberId, MemberToUpdateViewModel model, CancellationToken ct)
        {
            throw new NotImplementedException();
        }


    }
}

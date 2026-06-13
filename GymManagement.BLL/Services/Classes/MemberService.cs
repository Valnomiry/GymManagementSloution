using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Members;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _MemberRepository;
        private readonly IGenericRepository<MemberShip> _memberShipRepository;
        private readonly IGenericRepository<HealthRecord> _healthRecordRepository;
        private readonly IGenericRepository<Booking> _bookingRepository;

        public MemberService(IGenericRepository<Member> MemberRepository, IGenericRepository<MemberShip> memberShipRepository, IGenericRepository<HealthRecord> healthRecordRepository, IGenericRepository<Booking> BookingRepository)
        {
            _MemberRepository = MemberRepository;
            _memberShipRepository = memberShipRepository;
            _healthRecordRepository = healthRecordRepository;
            _bookingRepository = BookingRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _MemberRepository.GetAllAsync(ct: ct);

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

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct)
        {

            var member = await _MemberRepository.GetByIdAsync(memberId, ct);
            if (member == null) return null;

            var model = new MemberViewModel()
            {
                Photo = member.Photo,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DataOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Adress.BuildingNumber} - {member.Adress.Street} - {member.Adress.City}"

            };

            var activeMembership = await _memberShipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now);
            if (activeMembership is not null)
            {
                model.Phone = activeMembership.Plan.Name;
                model.MemberShipStartDate = activeMembership.CreatedAt.ToString();
                model.MemberShipEndDate = activeMembership.EndDate.ToString();
            }

            return model;
        }
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct)
        {
            //check email
            var emailExist = await _MemberRepository.AnyAsync(m => m.Email == model.Email, ct);

            //check phone
            var phoneExist = await _MemberRepository.AnyAsync(m => m.Phone == model.Phone, ct);

            if (emailExist || phoneExist) return false;

            var member = new Member()
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                Adress = new Adress()
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street,
                },
                HealthRecord = new HealthRecord()
                {
                    Height = model.HealthRecordViewModel.Height,
                    Weight = model.HealthRecordViewModel.Weight,
                    BloodType = model.HealthRecordViewModel.BloodType,
                    Note = model.HealthRecordViewModel.Note
                }
            };

            var count = await _MemberRepository.AddAsync(member, ct);
            return count > 0;
        }

        public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct)
        {
            var member = await _MemberRepository.GetByIdAsync(memberId, ct);
            if (member is null) return false;

            var hasSessions = await _bookingRepository.AnyAsync(b => b.MemberId == memberId, ct);
            if (hasSessions) return false;

            var count = await _MemberRepository.DeleteAsync(member, ct);
            return (count > 0);
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct)
        {
            var healthRecord = await _healthRecordRepository.FirstOrDefaultAsync(h => h.MemberId == memberId, ct);
            if (healthRecord is null) return null;

            var model = new HealthRecordViewModel()
            {
                Height = healthRecord.Height,
                Weight = healthRecord.Weight,
                BloodType = healthRecord.BloodType,
                Note = healthRecord.Note
            };
            return model;
        }

        public async Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int memberId, CancellationToken ct)
        {
            var member = await _MemberRepository.GetByIdAsync(memberId, ct);
            if (member is null) return null;

            var model = new MemberToUpdateViewModel()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Photo = member.Photo,
                City = member.Adress.City,
                Street = member.Adress.Street,
                BuildingNumber = member.Adress.BuildingNumber
            };
            return model;
        }

        public async Task<bool> UpdateMemberAsync(int memberId, MemberToUpdateViewModel model, CancellationToken ct)
        {
            var member = await _MemberRepository.GetByIdAsync(memberId, ct);
            if (member is null) return false;

            //check email
            var emailExist = await _MemberRepository.AnyAsync(m => m.Id != memberId && m.Email == model.Email, ct);

            //check phone
            var phoneExist = await _MemberRepository.AnyAsync(m => m.Id != memberId && m.Phone == model.Phone, ct);

            if (emailExist || phoneExist) return false;

            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Adress.Street = model.Street;
            member.Adress.BuildingNumber = model.BuildingNumber;
            member.Adress.City = model.City;

            var count = await _MemberRepository.UpdateAsync(member);
            return count > 0;

        }


    }
}

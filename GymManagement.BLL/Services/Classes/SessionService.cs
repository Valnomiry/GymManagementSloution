using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Sessions;
using GymManagement.DAL.Models;
using GymManagement.DAL.Models.Enums;

namespace GymManagement.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct)
        {
            if (model.EndDate <= model.StartDate) return Result.Validation("end date must be greater than start date");
            if (model.StartDate <= DateTime.UtcNow) return Result.Validation("start date must be in the future"); ;
            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("capacity must be between 1 and 25 ");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if (trainer == null) return Result.NotFound($"Trainer with id={model.TrainerId} is not found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId, ct);
            if (category == null) return Result.NotFound($"Category with id={model.CategoryId} is not found");

            var isValidSpec = Enum.TryParse<Specialty>(category.CategoryName, out var specialty);
            if (!isValidSpec || trainer.Specialty != specialty) return Result.Validation($"Can't create session  with trainer  id={model.TrainerId} ");

            var session = _mapper.Map<Session>(model);

            _unitOfWork.GetRepository<Session>().Add(session);
            var count = await _unitOfWork.SaveChangesAsync(ct);
            return count > 0 ? Result.Ok() : Result.Fail("faild to create session ");

        }


        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionWithTrainerAndCategoryAsync(ct);

            if (sessions == null || !sessions.Any()) return null;

            //var sessionMapping = sessions.Select(s => new SessionViewModel()
            //{
            //    Id = s.Id,
            //    Capacity = s.Capacity,
            //    CategoryName = s.Category.CategoryName,
            //    TrainerName = s.Trainer.Name,
            //    Description = s.Description,
            //    EndDate = s.EndDate,
            //    StartDate = s.StartDate
            //});
            var sessionMapping = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            foreach (var session in sessionMapping)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            }
            return sessionMapping;
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetAllTrainersForDropDownAsync(CancellationToken ct)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(false, ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetAllCategoriesForDropDownAsync(CancellationToken ct)
        {
            var categories = await _unitOfWork.GetRepository<Category>().GetAllAsync(false, ct);
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(categories);
        }

        public async Task<Result<SessionViewModel>> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetSessionByIdWithTrainerAndCategoryAsync(id, ct);
            if (session is null) return Result<SessionViewModel>.NotFound($"Session not found");

            var model = _mapper.Map<SessionViewModel>(session);

            model.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id, ct);
            return Result<SessionViewModel>.Ok(model);
        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, ct);
            if (session is null) return Result<UpdateSessionViewModel>.NotFound($"Session not found");

            if (session.StartDate <= DateTime.Now) return Result<UpdateSessionViewModel>.Validation($"Can't update session that has already started or finished");

            var bookedSlotsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id, ct);
            if (bookedSlotsCount > 0) return Result<UpdateSessionViewModel>.Validation($"Can't update session that has booked slots");


            return Result<UpdateSessionViewModel>.Ok(_mapper.Map<UpdateSessionViewModel>(session));
        }

        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, ct);
            if (session is null) return Result.NotFound($"Session not found");

            if (session.StartDate <= DateTime.Now) return Result.Validation($"Can't update session that has already started or finished");

            var bookedSlotsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id, ct);
            if (bookedSlotsCount > 0) return Result.Validation($"Can't update session that has booked slots");


            if (model.StartDate >= model.EndDate) return Result.Validation($"End date must be greater than start date");
            if (model.StartDate <= DateTime.Now) return Result.Validation($"Start date must be in the future");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if (trainer == null) return Result.NotFound($"Trainer with id={model.TrainerId} is not found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId, ct);
            if (category == null) return Result.NotFound($"Category with id={session.CategoryId} is not found");

            var isValidSpec = Enum.TryParse<Specialty>(category.CategoryName, out var specialty);
            if (!isValidSpec || trainer.Specialty != specialty) return Result.Validation($"Can't create session  with trainer  id={model.TrainerId} ");

            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;
            session.Description = model.Description;
            session.TrainerId = model.TrainerId;
            session.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Session>().Update(session);
            var count = await _unitOfWork.SaveChangesAsync(ct);

            return count > 0 ? Result.Ok() : Result.NotFound($"Failed to update session");
        }

        public async Task<Result> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, ct);
            if (session is null) return Result.NotFound($"Session not found");

            if(session.StartDate >= DateTime.Now) return Result.Validation($"Can't delete session not ended yet");

            var bookedSlotsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id, ct);
            if (bookedSlotsCount > 0) return Result.Validation($"Can't delete session that has booked slots");

            _unitOfWork.GetRepository<Session>().Delete(session);
            var count = await _unitOfWork.SaveChangesAsync(ct);

            return count > 0 ? Result.Ok() : Result.NotFound($"Failed to delete session");
        }
    }
}

using AutoMapper;
using GymManagementSystem.BLL.DTOS.Category;
using GymManagementSystem.BLL.DTOS.Session;
using GymManagementSystem.BLL.Services.interfaces;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class SessionService : ISesssionService
    {
        public IUnitOfWork _unitofwork { get; set; }
        public IMapper _mapper { get; set; }
        public SessionService(IUnitOfWork unitofwork, IMapper mapper)
        {
            _unitofwork= unitofwork;
            _mapper= mapper;
        }
        public async Task<IEnumerable<SessionsDto>> GetAllSessionsAsync(bool traking = false, CancellationToken ct = default)
        {
           var sessions =  await _unitofwork._sessionRepository.GetAllSessionsWithTrainerandCategory(traking, ct);
            var sessionsdto = sessions.Select(s => new SessionsDto()
            {
                Id = s.Id,
                Description = s.Description,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                CategoryName = s.Category.CategoryName,
                TrainerName = s.Trainer.Name,
                Capacity = s.Capacity
            }).ToList();
            foreach (var session in sessionsdto)
            {
                session.AvailableSlots = session.Capacity - await _unitofwork._sessionRepository.GetCountOfBookingSession(session.Id, ct);
            }
            return sessionsdto;
        }

        public async Task<bool> AddSessionAysnc(CreateSessionDto session, CancellationToken ct = default)
        {
            if (session.StartDate > session.EndDate || session.StartDate <= DateTime.Now)
                return false;
            if (session.Capacity <= 0)
                return false;
           
            var trainer =await  _unitofwork.GetRepo<Trainer>().GetByIDAsync(session.TrainerId, ct);
            var category = await _unitofwork.GetRepo<Category>().GetByIDAsync(session.CategoryId, ct);
            if (trainer == null || category == null)
                return false;
            if (category.CategoryName.ToLower() != trainer.Specialties.ToString().ToLower())
                return false;
            var inexistsession =await _unitofwork.GetRepo<Session>()
                .AnyAsync(s => trainer.Id == session.TrainerId && (s.EndDate >= session.StartDate && s.StartDate <= session.StartDate) || (s.StartDate >= session.StartDate && session.EndDate >= s.StartDate));
            if(inexistsession)
                return false;
            var newsession= _mapper.Map<Session>(session);
             _unitofwork._sessionRepository.ADD(newsession);
            var res = await _unitofwork.SaveChangesAsync(ct);
            return res;
        }

      

        public async Task<IEnumerable<TrainerDropDownListDto>> GetTrainerDropDownList(bool traking = false, CancellationToken ct = default)
        {
            var trainers = await _unitofwork.GetRepo<Trainer>().GetAllAsync(traking, ct);
           var droplist=  _mapper.Map<IEnumerable<TrainerDropDownListDto>>(trainers);
            if (!droplist.Any())
                return [];
            return droplist;
        }

        public async Task<IEnumerable<CategoryDropDownListDto>> GetCategoryDropDownList(bool traking = false, CancellationToken ct = default)
        {
            var categories = await _unitofwork.GetRepo<Category>().GetAllAsync(traking, ct);

           var droplist= _mapper.Map<IEnumerable<CategoryDropDownListDto>>(categories);
            if (!droplist.Any())
                return [];
            return droplist;


        }

        public async Task<bool> UpdateSessionAsync(int id, EditSessionDto updatedsession, CancellationToken ct = default)
        {
            if (updatedsession.StartDate > updatedsession.EndDate || updatedsession.StartDate <= DateTime.Now)
                return false;
            var inexistsession = await _unitofwork.GetRepo<Session>()
                .AnyAsync(s => updatedsession.TrainerId == s.TrainerId && s.Id!=id&&(s.EndDate >= updatedsession.StartDate && s.StartDate <= updatedsession.StartDate) || (s.StartDate >= updatedsession.StartDate && updatedsession.EndDate >= s.StartDate));
            if (inexistsession)
                return false;
            var session = await _unitofwork.GetRepo<Session>().GetByIDAsync(id, ct);
            if (session == null)
                return false;
            var trainer = await _unitofwork.GetRepo<Trainer>().GetByIDAsync(updatedsession.TrainerId, ct);
            var category = await _unitofwork.GetRepo<Category>().GetByIDAsync(session.CategoryId, ct);

            if (trainer.Specialties.ToString().ToLower() != category.CategoryName)
                return false;
            session.TrainerId = updatedsession.TrainerId;
            session.StartDate = updatedsession.StartDate;
            session.EndDate = updatedsession.EndDate;
            session.Description = updatedsession.Description;
            _unitofwork.GetRepo<Session>().Update(session);
            var res = await _unitofwork.SaveChangesAsync(ct);
            return res;


        }

        public async Task<EditSessionDto> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitofwork.GetRepo<Session>().GetByIDAsync(id, ct);
            if (session == null)
                return default;
            return _mapper.Map<EditSessionDto>(session);

        }

        public async Task<bool> DeleteSession(int id, CancellationToken ct = default)
        {
            var session = await _unitofwork.GetRepo<Session>().GetByIDAsync(id, ct);
            if (session == null)
                return false;
            if(session.StartDate <= DateTime.Now && session.EndDate >=DateTime.Now)
                return false;
            _unitofwork.GetRepo<Session>().Delete(session);
           var res =  await  _unitofwork.SaveChangesAsync(ct);
            return res;

        }

        public async Task<SessionsDto> GetSessionByIdAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitofwork._sessionRepository.GetSessionWithTrainerByIdAsync(id, ct);
            if (session == null)
                return default;
            var result = _mapper.Map<SessionsDto>(session);
            return result;
        }
    }
}

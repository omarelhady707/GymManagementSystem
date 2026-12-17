using AutoMapper;
using GymManagementSystem.BLL.DTOS.Plan;
using GymManagementSystem.BLL.Services.interfaces;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
           _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<bool> ADDPlanAsync(PlanDto plan, CancellationToken ct = default)
        {
            var planexist=await _unitOfWork.GetRepo<Plan>().AnyAsync(p=>p.Name == plan.Name);
            if (planexist)
                return false;
            var newplan = _mapper.Map<Plan>(plan);
          _unitOfWork.GetRepo<Plan>().ADD(newplan);
            var res = await _unitOfWork.SaveChangesAsync(ct);
            return  res;
        }

        public async Task<bool> ActivateorDeActivatePlanAsync(int id,bool isactive ,CancellationToken ct = default)
        {

            var plan = await _unitOfWork.GetRepo<Plan>().GetByIDAsync(id,ct);
            if (plan == null) return false;
            if (!isactive)
            {
                var membership =await _unitOfWork.GetRepo<MemberShip>().AnyAsync(ms => ms.PlanId == id&& ms.EndDate > DateTime.Now );
                if (membership) return false;
            }
            plan.IsActive = !isactive;
            plan.UpdateAt = DateTime.Now;
            _unitOfWork.GetRepo<Plan>().Update(plan);
            var res = await _unitOfWork.SaveChangesAsync(ct);


            return res;
        }

        public async Task<IEnumerable<PlanDto>> GetAllPlansAsync(bool tracking = false, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepo<Plan>().GetAllAsync(tracking, ct);
            var plansDto = plan.Select(p => new PlanDto()
            {
               Id= p.Id,
               Description= p.Description,
               Duration= p.Duration,
               IsActive= p.IsActive,
               Name= p.Name,
               Price=p.Price
              
            });
            return plansDto;
        }

        public async Task<PlanDto> GetplanById(int id, CancellationToken ct = default,bool tracking = false)
        {
           var planexist  =await _unitOfWork.GetRepo<Plan>().GetByIDAsync(id,ct);
            if (planexist==null)
                return null;
            return _mapper.Map<PlanDto>(planexist);
        }

        public async Task<bool> UpdatePlanAsync(int id,UpdatePlanDto updateplan, CancellationToken ct = default)
        {
           var oldpaln=await _unitOfWork.GetRepo<Plan>().GetByIDAsync(id,ct);
            if(oldpaln==null || !oldpaln.IsActive) return false;
            var membership = await _unitOfWork.GetRepo<MemberShip>().AnyAsync(ms => ms.PlanId == id && ms.EndDate > DateTime.Now);
            if (membership) return false;
            oldpaln.Description= updateplan.Description;
            oldpaln.Duration= updateplan.Duration;
            oldpaln.Price= updateplan.Price;
            _unitOfWork.GetRepo<Plan>().Update(oldpaln);
            var res = await _unitOfWork.SaveChangesAsync(ct);

            return res;
        }
    }
}

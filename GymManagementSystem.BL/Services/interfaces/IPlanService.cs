using GymManagementSystem.BLL.DTOS.Plan;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.interfaces
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanDto>> GetAllPlansAsync(bool tracking = false, CancellationToken ct = default);
        public Task<bool> ADDPlanAsync(PlanDto plan, CancellationToken ct = default);
        public Task<PlanDto> GetplanById(int id, CancellationToken ct = default, bool tracking = false);
        public Task<bool> UpdatePlanAsync(int id,UpdatePlanDto updateplan, CancellationToken ct = default);
        public Task<bool> ActivateorDeActivatePlanAsync(int id,bool active, CancellationToken ct = default);
  
    }
}

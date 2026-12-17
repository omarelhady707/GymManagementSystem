using GymManagementSystem.BLL.DTOS.Category;
using GymManagementSystem.BLL.DTOS.Session;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.interfaces
{
    public interface ISesssionService
    {
        public Task<IEnumerable<SessionsDto>> GetAllSessionsAsync(bool traking = false,CancellationToken ct= default);
        public Task<bool> AddSessionAysnc(CreateSessionDto session,CancellationToken ct = default);
        public Task<IEnumerable<TrainerDropDownListDto>> GetTrainerDropDownList(bool traking= false,CancellationToken ct = default);
        public Task<IEnumerable<CategoryDropDownListDto>> GetCategoryDropDownList(bool traking= false,CancellationToken ct = default);
        public Task<bool> UpdateSessionAsync(int id ,EditSessionDto session,CancellationToken ct = default);
        public Task<EditSessionDto> GetSessionToUpdateAsync(int id ,CancellationToken ct = default);
        public Task<bool> DeleteSession(int id ,CancellationToken ct = default);
        public Task<SessionsDto>GetSessionByIdAsync(int id ,CancellationToken ct = default);
    }
}

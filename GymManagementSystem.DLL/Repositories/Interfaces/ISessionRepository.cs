using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        public Task<IEnumerable<Session>> GetAllSessionsWithTrainerandCategory(bool traking = false, CancellationToken ct=default);
        public Task<Session> GetSessionWithTrainerByIdAsync(int id, CancellationToken ct=default);
        public Task<int>GetCountOfBookingSession(int sessionid,CancellationToken ct=default);
    }
}

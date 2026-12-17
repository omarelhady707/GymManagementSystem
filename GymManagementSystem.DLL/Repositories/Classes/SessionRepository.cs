using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Dbcontexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly AppDbcontext _dbcontext;
        public SessionRepository(AppDbcontext dbcontext):base(dbcontext) {
            _dbcontext = dbcontext;
                }
        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerandCategory(bool traking = false, CancellationToken ct = default)
        {
            var res = _dbcontext.Sessions.Include(s => s.Trainer).Include(s => s.Category);
            await res.ToListAsync();
            return res;
        }

        public async Task<int> GetCountOfBookingSession(int sessionid, CancellationToken ct = default)
        {
          var res =  await  _dbcontext.Bookings.CountAsync(b=>b.SessionId== sessionid ,ct);
            return res;
        }

        public async Task<Session> GetSessionWithTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var res = await _dbcontext.Sessions.Include(s => s.Trainer).FirstOrDefaultAsync(s => s.Id == id, ct);
            return res;
        }
    }
}

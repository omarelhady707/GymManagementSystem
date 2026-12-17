using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Dbcontexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbcontext _dbcontext;
        private readonly Dictionary<string, object> repos = [];
        public ISessionRepository _sessionRepository { get; }


        public UnitOfWork(AppDbcontext dbcontext, ISessionRepository sessionRepository)
        {
            _dbcontext = dbcontext;
            _sessionRepository= sessionRepository;
        }


        public IGenericRepository<TEntity> GetRepo<TEntity>() where TEntity : BaseEntity, new()
        {
            var type = typeof(TEntity).Name.ToString();
            if (repos.Any(r => r.Key == type))
            {
                return (GenericRepository<TEntity>) repos[type];
            }

            return new GenericRepository<TEntity>(_dbcontext);

        }

        public async Task<bool> SaveChangesAsync(CancellationToken ct) 
        {
           var res = await _dbcontext.SaveChangesAsync(ct);
            return res > 0;
        }
    }
}

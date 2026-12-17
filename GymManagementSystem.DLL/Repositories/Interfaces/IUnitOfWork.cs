using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.Dbcontexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public ISessionRepository _sessionRepository { get;  }

        public IGenericRepository<TEntity> GetRepo<TEntity>() where TEntity : BaseEntity,new();
        public Task<bool> SaveChangesAsync(CancellationToken ct);
    }
}

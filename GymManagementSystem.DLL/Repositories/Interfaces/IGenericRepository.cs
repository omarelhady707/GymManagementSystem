using GymManagementSystem.DAL.Models;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity , new()
    {
        public Task<IEnumerable<T>> GetAllAsync(bool tracking = false, CancellationToken ct = default);
        public Task<T?> GetByIDAsync(int id, CancellationToken ct = default,bool traking = false);
        public void ADD(T item);
        public void Update(T item);
        public void Delete(T item);
        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
        public Task<T?> FirstOrDefualt(Expression<Func<T, bool>> predicate, CancellationToken ct = default,bool traking =false);

    }
}

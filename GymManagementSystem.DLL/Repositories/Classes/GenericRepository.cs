using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Dbcontexts;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity , new()
    {
        private AppDbcontext _dbcontext;
        private readonly DbSet<T> dbSet;
        public GenericRepository(AppDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
            dbSet = _dbcontext.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            var item = tracking ? dbSet.ToListAsync() : dbSet.AsNoTracking().ToListAsync();
            return await item;
        }

        public async Task<T?> GetByIDAsync(int id, CancellationToken ct = default, bool traking = false)
        {
            var query = traking ? dbSet.AsTracking() : dbSet.AsNoTracking();

            var item = query.FirstOrDefaultAsync(t => t.Id == id, ct);
            return await item;
        }
        public void ADD(T item)
        {
            dbSet.Add(item);
        }
        public async Task<T?> FirstOrDefualt(Expression<Func<T, bool>> predicate, CancellationToken ct = default,bool traking=false)
        {
           var query= traking ? dbSet.AsTracking():dbSet.AsNoTracking();
            var res = await query.FirstOrDefaultAsync(predicate, ct);
           
            if(res == null)
                return default;
            return res;
        }


        public void Delete(T item)
        {
           _dbcontext.Remove(item);
        }



        public void Update(T item)
        {
            dbSet.Update(item);
        }

        public async Task<bool> AnyAsync(Expression<Func<T,bool>>predicate, CancellationToken ct = default)
        {
         var res =  await dbSet.AnyAsync(predicate,ct);
            return res; 
        }
    }
}

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;

namespace UniversityManagementSystem.Repositories
{
    public class BaseRepository<T>: IBaseRepository<T> where T : class
    {
        private readonly UniDbContext _context;
        internal DbSet<T> DbSet;
        public BaseRepository(UniDbContext context)
        {
            _context = context;
            this.DbSet = _context.Set<T>();
        }
        public async Task<T> Add(T entity)
        {
            var result=await DbSet.AddAsync(entity);
            return result.Entity;
        }
        public T Get(Expression<Func<T, bool>> filter)
        {
            IQueryable<T> query = DbSet;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }
        public IEnumerable<T> GetAll()
        {
            IQueryable<T> query = DbSet;
            return query.ToList();
        }
        public void Remove(T entity)
        {
            DbSet.Remove(entity);
        }
    }
}

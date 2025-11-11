using Microsoft.EntityFrameworkCore;
using Yummy.WebApi.Context;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        AppDbContext _context;
        DbSet<T> _set;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _set = _context.Set<T>();
        }

        public void Add(T entity)
        {
            _set.Add(entity);
            Save();
        }

        public void Delete(T entity)
        {
            _set.Remove(entity);
            Save();
        }

        public List<T> GetAll()
        {
            return _set.ToList();
        }

        public IQueryable<T> GetAllQueryable()
        {
            return _set.AsNoTracking();
        }

        public T GetById(int id)
        {
            return _set.Find(id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            _set.Update(entity);
            Save();
        }
    }
}

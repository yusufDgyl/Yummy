namespace Yummy.WebApi.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void Save();
        T GetById(int id);
        List<T> GetAll();
        IQueryable<T> GetAllQueryable();
    }
}

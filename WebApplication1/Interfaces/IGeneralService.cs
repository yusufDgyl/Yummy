using Yummy.WebApi.Entities;

namespace Yummy.WebApi.Interfaces
{
    public interface IGeneralService<T,T2,T3> where T: class
    {
        void Add(T entity); // AddDto
        void Delete(int id); 
        void Update(T2 entity, int id); // updateDto
        T3 GetById(int id); // getDto
        List<T3> GetAll(); // getDto
    }
}

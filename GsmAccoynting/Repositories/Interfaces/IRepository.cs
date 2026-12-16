using System.Collections.Generic;

namespace GsmAccoynting.Repositories.Interfaces
{
    public interface IRepository<T>
    {
        IReadOnlyList<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}
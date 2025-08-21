using System.Linq.Expressions;
using System.Net.NetworkInformation;

namespace exercise.webapi.Repository
{
    public interface IRepository<T>
    {
        Task<IEnumerable<T>> Get();
        Task<T> Insert(T entity);
        Task<T> Update(T entity);
        Task<T?> Delete(object id);
        Task Save();
        Task<T?> GetById(int id);
        //Task<T> GetById(int id, params Expression<Func<T, object>>[] includes);
        Task<T?> GetById(int id, Func<IQueryable<T>, IQueryable<T>> includeQuery);
        Task<IEnumerable<T>> GetWithIncludes(Func<IQueryable<T>, IQueryable<T>> includeQuery);
    }
}

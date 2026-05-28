using System.Linq.Expressions;

namespace Resturant.Models
{
    public interface IRepository<T> where T : class //where T is a class
    {
        //async tasks
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id, QueryOptions<T> options);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}

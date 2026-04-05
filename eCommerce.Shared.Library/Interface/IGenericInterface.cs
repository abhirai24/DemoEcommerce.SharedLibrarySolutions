
using System.Linq.Expressions;
using System.Text;
using eCommerce.Shared.Library.Responses;

namespace eCommerce.Shared.Library.Interface
{
    internal interface IGenericInterface<T> where T : class
    {
        Task<Response> CreateAsync(T entity);

        Task<Response> UpdateAsync(T entity);

        Task<Response> DeleteAsync(Guid id);

        Task<IEnumerable<T>> GetAllAsync();

        Task<T> FindByIdAsync(int id);

        Task<T> GetByAsync(Expression<Func<T, bool>> predicate);

    }
}

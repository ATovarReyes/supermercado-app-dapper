using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SupermercadoCRUD.Shared.Aplicacion
{
    public interface IGenericRepository<T>
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> CountAsync();
        Task<IEnumerable<T>> FindAsync(Func<T, bool> predicate);
    }
}



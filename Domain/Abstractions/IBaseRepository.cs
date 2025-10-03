using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Abstractions
{
    public interface IBaseRepository<T>
    {
        Task<T> GetById(int id);
        Task<PaginatedResult<T>> GetAll(int page,int pageSize);
        Task<List<T>> GetAll();
        Task<T> Create(T entity);
        Task<List<T>> CreateRange(List<T> entities);
        Task<T> Update(T entity);
        Task<bool> Delete(int id);
    }
}

using Domain.Abstractions;
using Domain.Utils;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;

        public BaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<T> Create(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            return entity;
        }

        public async Task<List<T>> CreateRange(List<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
            return entities;
        }

        //public async Task<List<T>> CreateRange(List<T> entities)
        //{
        //    await _context.Set<T>().AddRangeAsync(entities);
        //    return entities;
        //}

        public async Task<bool> Delete(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            _context.Set<T>().Remove(entity);
            return true;
        }

        public Task<bool> Delete(T id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<PaginatedResult<T>> GetAll(int page, int pageSize)
        {
            var result = await _context.Set<T>().Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var count = await _context.Set<T>().CountAsync();
            return new PaginatedResult<T>(result, count, page, pageSize);

        }

        public async Task<T> GetById(int id)
        {
            return await _context.Set<T>().FindAsync(id);

        }

        public async Task<T> Update(T entity)
        {
            return _context.Set<T>().Update(entity).Entity;
        }
    }
}

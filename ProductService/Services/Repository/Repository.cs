
using Microsoft.EntityFrameworkCore;
using ProductService.Data;

namespace ProductService.Services.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<T> AddAsync<T>(T entity) where T : class
        {
           await  _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync<T>(int id) where T : class
        {
            _context.Set<T>().Remove(await GetByIdAsync<T>(id));
            _context.SaveChanges();
        }
        public async Task DeleteAsync<T>(Guid id) where T : class
        {
            _context.Set<T>().Remove(await GetByIdAsync<T>(id));
            _context.SaveChanges();
        }

        public Task<T1> FirstOrDefaultAsync<T1>(Func<T1, bool> predicate) where T1 : class
        {
            var entity = _context.Set<T1>().FirstOrDefault(predicate);
            return Task.FromResult(entity);
        }

        public async Task<List<T>> GetAllAsync<T>(Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            return await query.ToListAsync();
        }

        public async Task<T> GetByIdAsync<T>(int id, Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e,"Id") == id);
        }
        public async Task<T> GetByIdAsync<T>(Guid id,Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            return await query.FirstOrDefaultAsync(e => EF.Property<Guid>(e,"Id") == id);
        }
        //public async Task<T> GetByIdAsync<T>(int id) where T : class
        //{
        //    var entity = await _context.Set<T>().FindAsync(id);
        //    return entity;
        //}

        public async Task<T> GetByIdAsync<T>(Guid id) where T : class
        {
            var entity = await _context.Set<T>().FindAsync(id);
            return entity;
        }
        public T Update<T>(T entity) where T : class
        {      
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
            return entity;
            
        }
    }
}

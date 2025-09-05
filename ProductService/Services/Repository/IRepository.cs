namespace ProductService.Services.Repository
{
    public interface IRepository<out T> where T : class
    {
        //public Task<List<T>> GetAllAsync<T>() where T : class;
        Task<List<T>> GetAllAsync<T>(Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class;

        //public Task<T> GetByIdAsync<T>(int id) where T : class;
        public Task<T> GetByIdAsync<T>(int id, Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class;
        // public Task<T> GetByIdAsync<T>(Guid id) where T : class;
        public Task<T> GetByIdAsync<T>(Guid id,Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class;

        public Task<T> AddAsync<T>(T entity) where T : class;
        public T Update<T>(T entity) where T : class;
        public Task DeleteAsync<T>(int id) where T : class;
        public Task DeleteAsync<T>(Guid id) where T : class;
        public Task<T> FirstOrDefaultAsync<T>(Func<T, bool> predicate) where T : class;

    }
}

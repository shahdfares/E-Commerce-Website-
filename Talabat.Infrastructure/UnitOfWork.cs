using System.Collections;
using Talabat.Core.Entity;
using Talabat.Core.RepositoryContract;
using Talabat.Infrastructure.Data;
using Talabat.Infrastructure.Data.Repository;

namespace Talabat.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
       
        private Hashtable _repository;
       
        private readonly StoreDbContext _dbContext;
        public UnitOfWork(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
            _repository = new Hashtable();
        }
        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var key = typeof(T).Name;

            if (!_repository.ContainsKey(key))
            {
                var repository = new GenericRepository<T>(_dbContext);
                _repository.Add(key, repository);
            }
            return _repository[key] as IGenericRepository<T>;
        }
        public async Task<int> CompleteAsync()
                     => await _dbContext.SaveChangesAsync();

        public ValueTask DisposeAsync()
                    => _dbContext.DisposeAsync();
    }
}

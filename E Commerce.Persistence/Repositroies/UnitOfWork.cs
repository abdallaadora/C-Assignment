using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entites;
using E_Commerce.Persistence.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Repositroies
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        private readonly Dictionary<Type, object> repositroies = [];

        public UnitOfWork(StoreDbContext dbContext)
        {
           _dbContext = dbContext;
        }
        public async Task<int> SaveChangesAsync() => await _dbContext.SaveChangesAsync();
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>, new()
        {
           var EntityType = typeof(TEntity);

            if (repositroies.TryGetValue(EntityType, out object? repository))
                return (IGenericRepository<TEntity, TKey>)repository;
            var NewRepo = new GenericRepository<TEntity , TKey>(_dbContext);
            repositroies[EntityType] = NewRepo;

            return NewRepo;

        }

      
    }
}

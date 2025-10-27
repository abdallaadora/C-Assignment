using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity , new()
    {
        // GetById
        TEntity? GetById(int Id);
        // GetAll
        IEnumerable<TEntity> GetAll(Func<TEntity,bool>? condition = null);
        // Add
        void Add(TEntity entity);
        // Update
        void Update(TEntity entity);
        // Delete
        void Delete(TEntity entity);
    }
}

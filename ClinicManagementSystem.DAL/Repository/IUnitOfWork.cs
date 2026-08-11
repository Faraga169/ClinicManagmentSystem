using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.DAL.Repository
{
    public interface IUnitOfWork:IAsyncDisposable
    {

        IGenericRepository<TKey, TEntity> Repository<TKey, TEntity>() where TEntity : BaseEntity<TKey>;

     
        Task<int> CompleteAsync();

    }
}

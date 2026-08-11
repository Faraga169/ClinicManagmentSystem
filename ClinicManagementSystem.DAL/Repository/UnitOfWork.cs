using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.DbContext;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.DAL.Repository
{
    public class UnitOfWork(ClinicManagmentContext clinicManagmentContext) : IUnitOfWork
    {

        private readonly Dictionary<string, object> _repository = new Dictionary<string, object>();

        public IGenericRepository<TKey, TEntity> Repository<TKey, TEntity>() where TEntity : BaseEntity<TKey>
        {
            var Entity=typeof(TEntity).Name;
            if (!_repository.ContainsKey(Entity))
            {
                var repositoryinstance = new GenericRepository<TKey, TEntity>(clinicManagmentContext);
                _repository[Entity] = repositoryinstance;
               
            }

                return (IGenericRepository<TKey, TEntity>)_repository[Entity];

        }


        public async Task<int> CompleteAsync()
        {
           return await clinicManagmentContext.SaveChangesAsync();
        }

        public ValueTask DisposeAsync()
        {
            return clinicManagmentContext.DisposeAsync();
        }
    }
}

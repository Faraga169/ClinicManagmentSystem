using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Specification;

namespace ClinicManagementSystem.DAL.Repository
{
    public interface IGenericRepository<Tkey,TEntity> where TEntity:BaseEntity<Tkey>
    {
        public Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<Tkey,TEntity> spec = null!);

        public Task<TEntity?> GetEntityByIdAsync(ISpecification<Tkey,TEntity> spec = null!);

        public Task AddAsync(TEntity entity);

        public void Delete(TEntity entity);

        public void Update(TEntity entity);

    }
}

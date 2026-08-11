using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.DbContext;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Specification;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.DAL.Repository
{
    public class GenericRepository<Tkey, TEntity>(ClinicManagmentContext clinicManagmentContext) : IGenericRepository<Tkey, TEntity> where TEntity : BaseEntity<Tkey>
    {

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<Tkey, TEntity> spec = null!)
        {
            if (spec == null)
            {
                return await clinicManagmentContext.Set<TEntity>().ToListAsync();
            }
            return await SpecificationEvaluator<Tkey, TEntity>.GetQuery(clinicManagmentContext.Set<TEntity>(),spec).AsNoTracking().ToListAsync();
            
        }

        public async Task<TEntity?> GetEntityByIdAsync(ISpecification<Tkey, TEntity> spec = null!)
        {
            
          
            return await SpecificationEvaluator<Tkey, TEntity>.GetQuery(clinicManagmentContext.Set<TEntity>(), spec).AsNoTracking().FirstOrDefaultAsync();
           
            
        }

        public async Task AddAsync(TEntity entity)
        {
           await clinicManagmentContext.Set<TEntity>().AddAsync(entity);
        }

        public void Update(TEntity entity)
        {
            clinicManagmentContext.Set<TEntity>().Update(entity);
        }
        public void Delete(TEntity entity)
        {
            clinicManagmentContext.Set<TEntity>().Remove(entity);
        }
      
    }
}

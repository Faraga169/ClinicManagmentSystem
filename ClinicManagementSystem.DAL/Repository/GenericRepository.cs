using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ClinicManagementSystem.DAL.presistence.DbContext;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Specification;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.DAL.Repository
{
    public class GenericRepository<Tkey, TEntity> : IGenericRepository<Tkey, TEntity> where TEntity : BaseEntity<Tkey>
    {
        private readonly ClinicManagmentContext _context;

        public GenericRepository(ClinicManagmentContext clinicManagmentContext)
        {
            _context = clinicManagmentContext;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<Tkey, TEntity>? spec = null)
        {
            if (spec == null)
            {
                return await _context.Set<TEntity>().ToListAsync();
            }
            return await SpecificationEvaluator<Tkey, TEntity>.GetQuery(_context.Set<TEntity>(), spec).AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetEntityByIdAsync(ISpecification<Tkey, TEntity>? spec = null)
        {
            return await SpecificationEvaluator<Tkey, TEntity>.GetQuery(_context.Set<TEntity>(), spec).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task AddAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
        }

        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
        }

        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }
    }
}

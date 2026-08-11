using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.DAL.Specification
{
    public class SpecificationEvaluator<Tkey,TEntity> where TEntity:BaseEntity<Tkey>
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> queryinput, ISpecification<Tkey, TEntity> spec) {

            var Query = queryinput;

            if (spec.Criteria != null) {

                Query = Query.Where(spec.Criteria);
            }

            if (spec.OrderBy != null) { 
            
                Query= Query.OrderBy(spec.OrderBy);
            }

            if (spec.OrderByDescending != null) { 
            
                Query=Query.OrderByDescending(spec.OrderByDescending);
            }

            Query = spec.Includes.Aggregate(Query, (current, include) => current.Include(include));

            return Query;

        
        }

    }
}

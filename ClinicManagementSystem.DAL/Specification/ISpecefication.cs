using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.DAL.Specification
{
    public interface ISpecification<Tkey,TEntity> where TEntity:BaseEntity<Tkey>
    {
        public Expression<Func<TEntity, bool>> Criteria { get;  }

        public List<Expression<Func<TEntity, object>>> Includes { get;  }

       public Expression<Func<TEntity, object>> OrderBy { get; }
       public Expression<Func<TEntity, object>> OrderByDescending { get; }
    }
}

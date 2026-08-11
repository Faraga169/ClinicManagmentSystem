using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.DAL.Specification
{
    public abstract class BaseSpecification<Tkey,TEntity> : ISpecification<Tkey,TEntity> where TEntity:BaseEntity<Tkey>
    {

        public BaseSpecification(Expression<Func<TEntity,bool>> criteria)
        {
            Criteria= criteria;
        }
        public Expression<Func<TEntity, bool>> Criteria { get;}

        public List<Expression<Func<TEntity, object>>> Includes { get; } = new ();

        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }


        protected void AddInclude(Expression<Func<TEntity,object>> include) { 
        
            Includes.Add(include);
        }

        protected void AddOrderbyAsc(Expression<Func<TEntity, object>> orderAsc) { 
        
            OrderBy= orderAsc;
        }

        protected void AddOrderbyDesc(Expression<Func<TEntity, object>> orderDesc)
        {

            OrderByDescending= orderDesc;
        }
    }

}

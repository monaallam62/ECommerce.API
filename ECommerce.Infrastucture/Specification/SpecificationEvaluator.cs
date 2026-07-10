using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastucture.Specification
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> entrypoint, ISpecification<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>
        {
            //1)EntryPoint
            var query = entrypoint;
            ////2)Where()
            ////3)Include()
            //if (spec.IncludeExpressions.Any())
            //{
            //    foreach (var expression in spec.IncludeExpressions)
            //    {
            //        query = query.Include(expression);
            //    }
            //}
             query = spec.IncludeExpressions.Aggregate(query, (current, nextExp) => current.Include(nextExp));
            return query;
        }
    }
}

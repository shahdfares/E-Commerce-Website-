using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entity;
using Talabat.Core.Specification;

namespace Talabat.Infrastructure
{
    public class SpecificationEvaluator <TEntity> where TEntity : BaseEntity
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecification<TEntity> spec)
        {
            var query = inputQuery;     // _dbContext.Set<Product>()

            //Where
            if(spec.Criteria is { })  // P => P. Id == id 
                query = query.Where(spec.Criteria);

            /*Include
             * P =. P.Brand
             * P => P.Category
             */

            //Sort
            if(spec.OrderBy is { } )
                query = query.OrderBy(spec.OrderBy);

            else if(spec.OrderByDesc is { } )
                query = query.OrderByDescending(spec.OrderByDesc);

            //Pagination 
            if (spec.IsPagination) 
                 query = query.Skip(spec.Skip).Take(spec.Take);

            //Include
            query = spec.Include.Aggregate(query, (cureentQuery, inputExpression) => cureentQuery.Include(inputExpression));

            return query;
        }
    }
}

using Naava.Infrastructure.Specifications.Interfaces;

namespace Naava.Infrastructure.Specifications
{
    public class SpecificationEvaluator<TEntity> where TEntity : class
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> query, ISpecification<TEntity> specification)
        {
            IOrderedQueryable<TEntity> temp = null;
            Console.WriteLine($"inside  query : {query.GetType()}");


            if (specification.Criteria != null)
            {
                Console.WriteLine($"entered  criteria");

                query = query.Where(specification.Criteria);
                Console.WriteLine($"exited  criteria");

            }
            if (specification.IncludeExp != null)
            {
                Console.WriteLine($"entered  includeExp");
                query = specification.IncludeExp(query);
                Console.WriteLine($"exited  includeExp");

            }
            if (specification.OrderBy != null)
            {
                Console.WriteLine($"entered  orderby");

                temp = query.OrderBy(specification.OrderBy);
                query = temp;
                Console.WriteLine($"exited  includeExp");

            }
            else if (specification.OrderByDescending != null)
            {
                Console.WriteLine($"entered  orderByDec");

                query = specification.OrderByDescending(query);
                // temp = query.(specification.OrderByDescending);
                // query = temp;
                Console.WriteLine($"exited  orderByDec");

            }

            if (specification.GroupBy != null)
            {
                Console.WriteLine($"entered  groupBy");

                query = query.GroupBy(specification.GroupBy).SelectMany(x => x);
                Console.WriteLine($"exited  groupBy");

            }
            if (specification.ThenBy != null)
            {
                Console.WriteLine($"entered  thenBy");

                query = temp.ThenBy(specification.ThenBy);
                Console.WriteLine($"exited  thenBy");

            }


            if (specification.IsPagingEnabled)
            {
                Console.WriteLine($"entered  IsPagingEnabled");

                query = query.Skip(specification.Skip)
                             .Take(specification.Take);
                Console.WriteLine($"exited  IsPagingEnabled");

            }
            try
            {
                var cl = query.ToList();


                Console.WriteLine($"return  query");
                Console.WriteLine($"{cl.Count}");
            }
            catch (Exception ex)
            {

                Console.WriteLine($"{ex.StackTrace}");

            }

            return query;
        }
    }
}

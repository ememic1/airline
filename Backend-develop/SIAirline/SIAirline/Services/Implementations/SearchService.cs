using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Services.Interfaces;
using System.Linq.Expressions;

namespace SIAirline.Services.Implementations
{
    public class SearchService : ISearchService
    {
        private readonly ApplicationDbContext _context;

        public SearchService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<T>> Search<T>(string term, string[] propertiesToSearch) where T : class
        {
            var query = _context.Set<T>().AsQueryable();
            var parameter = Expression.Parameter(typeof(T), "x");
            var startsWithMethod = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });
            var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);

            Expression? combinedExpression = null;

            foreach (var propertyName in propertiesToSearch)
            {
                var property = typeof(T).GetProperty(propertyName);
                if (property != null && property.PropertyType == typeof(string))
                {
                    var propertyAccess = Expression.Property(parameter, property);
                    var toLower = Expression.Call(propertyAccess, toLowerMethod);
                    var termConstant = Expression.Constant(term.ToLower());
                    var startsWith = Expression.Call(toLower, startsWithMethod, termConstant);

                    combinedExpression = combinedExpression == null
                        ? startsWith
                        : Expression.OrElse(combinedExpression, startsWith);
                }
            }

            if (combinedExpression == null)
                return Enumerable.Empty<T>();

            var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);
            return await query.Where(lambda).ToListAsync();
        }
    }
}

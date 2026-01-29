using JL.IotEdge.DataDictionaries.Aggregates;

namespace JL.IotEdge.EntityFrameworkCore.DataDictionaries;

public static class DataDictionaryEfCoreQueryableExtensions
{
    public static IQueryable<DataDictionary> IncludeDetails(this IQueryable<DataDictionary> queryable, bool include = true)
    {
        return !include ? queryable : queryable.Include(x => x.Details);
    }
}
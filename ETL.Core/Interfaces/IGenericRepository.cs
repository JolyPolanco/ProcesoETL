

namespace ETL.Core.Interfaces
{
    public interface IGenericRepository<T>
    {
        Task<List<T>> GetAllListAsync();
        IQueryable<T> GetAllQuery();

        Task InsertBulkAsync(List<T> entities, bool SetOutputIdentity=false);
    }
}

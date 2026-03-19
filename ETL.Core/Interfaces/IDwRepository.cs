using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Core.Interfaces
{
    public interface IDwRepository< T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task InsertBulkAsync(List<T> entities);
    }
}

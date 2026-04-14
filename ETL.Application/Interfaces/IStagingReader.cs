using ETL.Core.Entities.Csv;
using proceso_etl.Entities.Db.fact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Application.Interfaces
{
    public interface IStagingReader
    {
        Task<List<CustomerCsvModel>> GetCustomersAsync();
        Task<List<ProductCsvModel>> GetProductsAsync();
        Task<List<OrderCsvModel>> GetOrdersAsync();
        Task<List<OrderDetail>> GetOrderDetailsAsync();
    }
}


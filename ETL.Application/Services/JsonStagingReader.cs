using ETL.Application.Interfaces;
using ETL.Core.Entities.Csv;
using proceso_etl.Entities.Db.fact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ETL.Application.Services
{
    public class JsonStagingReader : IStagingReader
    {
        private string GetPath(string file) =>
    Path.Combine(AppContext.BaseDirectory, "Temp", file);

        public async Task<List<CustomerCsvModel>> GetCustomersAsync() =>
            await ReadAsync<List<CustomerCsvModel>>("customers.json");

        public async Task<List<ProductCsvModel>> GetProductsAsync() =>
            await ReadAsync<List<ProductCsvModel>>("products.json");

        public async Task<List<OrderCsvModel>> GetOrdersAsync() =>
            await ReadAsync<List<OrderCsvModel>>("orders.json");

        public async Task<List<OrderDetail>> GetOrderDetailsAsync() =>
            await ReadAsync<List<OrderDetail>>("order_details.json");

        private async Task<T> ReadAsync<T>(string file)
        {
            var json = await File.ReadAllTextAsync(GetPath(file));
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}

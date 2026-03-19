

using ETL.Application.Interfaces;
using ETL.Core.Interfaces;
using System.Text.Json;

namespace ETL.Infraestructure.ExternalServices
{
    public class ApiExtractor<TEntity>: IApiExtractor<TEntity>
    {
        private readonly HttpClient _httpClient;
        public ApiExtractor(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<TEntity>> ExtractAsync(string url)
        {
            var response= await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json= await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<IEnumerable<TEntity>>(json);
            return data ?? new List<TEntity>();
        }

    }
}

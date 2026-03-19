using ETL.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ETL.Application.Services
{
    public class TempFileSaver : ITempFileSaver 
    {
        private readonly string _basePath;

        public TempFileSaver()
        {
            _basePath = Path.Combine(AppContext.BaseDirectory, "Temp");

            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);
        }

        public async Task SaveAsync<T>(IEnumerable<T> data, string fileName)
        {
            var filePath = Path.Combine(_basePath, fileName);

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(filePath, json);
        }
    }
}


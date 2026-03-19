using CsvHelper;
using ETL.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proceso_etl.Service
{
    public class CsvExtractor <TEntity>: IExtractor<TEntity>
    {

        public Task<IEnumerable<TEntity>> ExtractAsync(string filePath)
        {
            IEnumerable<TEntity> Read()
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                foreach (var record in csv.GetRecords<TEntity>())
                {
                    yield return record;
                }
            }

            return Task.FromResult(Read());
        }
    }
    
}

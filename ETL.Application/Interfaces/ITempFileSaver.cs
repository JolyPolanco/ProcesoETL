using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Application.Interfaces
{
    public interface ITempFileSaver
    {
        Task SaveAsync<T>(IEnumerable<T> data, string fileName);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Application.Interfaces
{
    public interface ICsvLoaderOrquestrator
    {
        public Task LoadAllCsvs();
    }
}

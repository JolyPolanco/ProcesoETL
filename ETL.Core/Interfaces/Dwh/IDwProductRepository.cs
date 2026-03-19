using proceso_etl.Entities.Dwh;
using proceso_etl.Entities.Dwh.dim;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Core.Interfaces.Dwh
{
    public interface IDwProductRepository :  IGenericRepository<Product>
    {
    }
}

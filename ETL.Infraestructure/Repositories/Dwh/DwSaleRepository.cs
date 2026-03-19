using ETL.Core.Interfaces.Dwh;
using ETL.Infraestructure.Contexts;
using proceso_etl.Entities.Dwh.dim;
using proceso_etl.Entities.Dwh.fact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Infraestructure.Repositories.Dwh
{
    public class DwSaleRepository : DwGenericRepository<Sale>, IDwSaleRepository
    {
    
public DwSaleRepository(AnalyticDbContext context) : base(context)
        {
        }
    }
}

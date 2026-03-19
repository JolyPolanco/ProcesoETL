using ETL.Core.Interfaces.Dwh;
using ETL.Infraestructure.Contexts;
using proceso_etl.Entities.Dwh;
using proceso_etl.Entities.Dwh.dim;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Infraestructure.Repositories.Dwh
{
    public class DwOrderStatusRepository : DwGenericRepository<OrderStatus>, IDwOrderStatusRepository
    {
        public DwOrderStatusRepository(AnalyticDbContext context) : base(context)
        {
        }
    }
}

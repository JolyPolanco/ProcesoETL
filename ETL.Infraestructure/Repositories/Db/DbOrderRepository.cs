

using ETL.Core.Interfaces.Db;
using proceso_etl.Entities.Db.fact;
using proceso_etl.Models;

namespace ETL.Infraestructure.Repositories.Db
{
    public class DbOrderRepository : DbGenericRepository<Order>, IDbOrderRepository
    {
        public DbOrderRepository(SalesDBContext context) : base(context)
        {
        }
    }
}

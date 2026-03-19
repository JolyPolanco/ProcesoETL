using ETL.Core.Interfaces.Db;
using proceso_etl.Entities.Db.fact;
using proceso_etl.Models;


namespace ETL.Infraestructure.Repositories.Db
{
    public class DbOrderDetailsRepository : DbGenericRepository<OrderDetail>, IDbOrderDetailsRepository
    {
        public DbOrderDetailsRepository(SalesDBContext context) : base(context)
        {
        }
    }
}

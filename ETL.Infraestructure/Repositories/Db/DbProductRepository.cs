

using ETL.Core.Interfaces.Db;
using proceso_etl.Entities.Db.dim;
using proceso_etl.Models;

namespace ETL.Infraestructure.Repositories.Db
{
    public class DbProductRepository : DbGenericRepository<Product>, IDbProductRepository
    {
        public DbProductRepository(SalesDBContext context) : base(context)
        {
        }
    }
}

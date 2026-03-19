using ETL.Core.Interfaces;
using ETL.Core.Interfaces.Db;
using proceso_etl.Entities.Db.dim;
using proceso_etl.Models;


namespace ETL.Infraestructure.Repositories.Db
{
    public class DbCustomerRepository : DbGenericRepository<Customer>, IDbCustomerRepository
    {
        public DbCustomerRepository(SalesDBContext context) : base(context)
        {
        }
    }
}

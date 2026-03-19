using ETL.Core.Interfaces.Db;
using proceso_etl.Entities.Db.dim;
using proceso_etl.Models;


namespace ETL.Infraestructure.Repositories.Db
{
    public class DbCountryRepository : DbGenericRepository<Country>, IDbCountrytRepository
    {
        public DbCountryRepository(SalesDBContext context) : base(context)
        {
        }
    }
}

using ETL.Core.Interfaces.Dwh;
using ETL.Infraestructure.Contexts;
using proceso_etl.Entities.Dwh.dim;


namespace ETL.Infraestructure.Repositories.Dwh
{
    public class DwCustomerRepository : DwGenericRepository<Customer>, IDwCustomerRepository
    {
        public DwCustomerRepository(AnalyticDbContext context) : base(context)
        {
        }
    }
}

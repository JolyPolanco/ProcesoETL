using ETL.Core.Interfaces.Dwh;
using ETL.Infraestructure.Contexts;
using proceso_etl.Entities.Dwh.dim;


namespace ETL.Infraestructure.Repositories.Dwh
{
    public class DwProductRepository : DwGenericRepository<Product>, IDwProductRepository
    {
        public DwProductRepository(AnalyticDbContext context) : base(context)
        {
        }
    }
}

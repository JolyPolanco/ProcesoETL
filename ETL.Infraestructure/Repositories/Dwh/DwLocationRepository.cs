using ETL.Core.Interfaces.Dwh;
using ETL.Infraestructure.Contexts;
using proceso_etl.Entities.Dwh.dim;

namespace ETL.Infraestructure.Repositories.Dwh
{
    public class DwLocationRepository : DwGenericRepository<Location>, IDwLocationRepository
    {
        public DwLocationRepository(AnalyticDbContext context) : base(context)
        {
        }
    }
}

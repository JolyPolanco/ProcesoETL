using ETL.Core.Interfaces;
using ETL.Core.Interfaces.Dwh;
using ETL.Infraestructure.Contexts;
using proceso_etl.Entities.Dwh.dim;


namespace ETL.Infraestructure.Repositories.Dwh
{
    public class DwTimeRepository : DwGenericRepository<Time>, IDwTimeRepository
    {
        public DwTimeRepository(AnalyticDbContext context) : base(context)
        {
        }
    }
}

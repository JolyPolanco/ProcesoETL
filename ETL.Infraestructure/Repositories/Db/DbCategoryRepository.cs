using ETL.Core.Interfaces.Db;
using proceso_etl.Entities.Db.dim;
using proceso_etl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Infraestructure.Repositories.Db
{
    public class DbCategoryRepository : DbGenericRepository<Category>, IDbCategoryRepository
    {
        public DbCategoryRepository(SalesDBContext context) : base(context)
        {
        }
    }
}

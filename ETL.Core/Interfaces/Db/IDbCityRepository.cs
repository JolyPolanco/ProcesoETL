using DocumentFormat.OpenXml.Bibliography;
using proceso_etl.Entities.Db.dim;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Core.Interfaces.Db
{
    public interface IDbCityRepository: IGenericRepository<proceso_etl.Entities.Db.dim.City>
    {
    }
}

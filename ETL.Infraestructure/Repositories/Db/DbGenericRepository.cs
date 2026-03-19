using EFCore.BulkExtensions;
using ETL.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using proceso_etl.Models;

namespace ETL.Infraestructure.Repositories.Db
{
    public class DbGenericRepository<T>: IGenericRepository<T> where T : class
    {
        private readonly SalesDBContext _context;
       

        public DbGenericRepository(SalesDBContext context)
        {
            _context = context;
          
        }

       

        public  async Task<List<T>> GetAllListAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public IQueryable<T> GetAllQuery()
        {
            return  _context.Set<T>().AsQueryable();

        }

        public async Task InsertBulkAsync(List<T> entities, bool SetOutputIdentity=false)
        {
            if (SetOutputIdentity)
            {
                await _context.BulkInsertAsync(entities, opt =>
                {
                    opt.SetOutputIdentity = SetOutputIdentity;
                });

            }
            else
            {
                await _context.BulkInsertAsync(entities);
            }
        }
    }
}

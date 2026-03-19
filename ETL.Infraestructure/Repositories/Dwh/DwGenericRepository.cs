using EFCore.BulkExtensions;
using ETL.Core.Interfaces;
using ETL.Infraestructure.Contexts;
using Microsoft.EntityFrameworkCore;


namespace ETL.Infraestructure.Repositories.Dwh
{
    public class DwGenericRepository<T>: IGenericRepository<T> where T : class
    {


        private readonly AnalyticDbContext _context;


        public DwGenericRepository(AnalyticDbContext context)
        {
            _context = context;

        }
        public async Task<List<T>> GetAllListAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public IQueryable<T> GetAllQuery()
        {
            return _context.Set<T>().AsQueryable();

        }

        public async Task InsertBulkAsync(List<T> entities, bool SetOutputIdentity = false)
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

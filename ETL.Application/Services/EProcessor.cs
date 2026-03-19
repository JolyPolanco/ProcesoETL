using ETL.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Application.Services
{
    public class EProcessor: IEProcesor
    {

        private readonly IEnumerable<IDbLoader> _loaders;

        public EProcessor(IEnumerable<IDbLoader> loaders)
        {
            _loaders = loaders;
        }

        public async Task RunAsync()
        {
            foreach (var loader in _loaders)
            {
                await loader.LoadAsync();
            }
        }
    }
}

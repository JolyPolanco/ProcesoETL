using ETL.Application.Interfaces;
using ETL.Application.Interfaces.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Application.Services
{
    public class CsvLoaderOrquestrator : ICsvLoaderOrquestrator
    {
        private readonly IDbProductLoader _productService;
        private readonly IDbCustomerLoader _customerService;
        private readonly IDbOrderLoader _orderService;

        public CsvLoaderOrquestrator(IDbProductLoader productService,
            IDbCustomerLoader customerService,
            IDbOrderLoader orderService)
        {
            _productService=productService;
            _customerService = customerService;
            _orderService = orderService;

        }
        public  async Task LoadAllCsvs()
        {
            await _productService.LoadAsync();
            await _customerService.LoadAsync();
            await _orderService.LoadAsync();
        }
    }
}

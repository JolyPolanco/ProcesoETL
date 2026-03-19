using DocumentFormat.OpenXml.Drawing.Charts;
using ETL.Application.Interfaces;
using ETL.Application.Interfaces.Db;
using ETL.Core.Entities.Csv;
using ETL.Core.Interfaces.Db;
using proceso_etl.Entities.Db.dim;
using proceso_etl.Service;
using System.Text;


namespace ETL.Application.Services
{
    public class ExtractorOrquestrator : IExtractorOrquestrator
    {
        private IApiExtractor<Product> _productApiExtractor;
        private readonly IApiExtractor<Customer> _customerApiExtractor;
        private readonly IDbOrderDetailsRepository _orderDetailsRepository;
        private readonly ITempFileSaver _tempFileSaver;

        public ExtractorOrquestrator(
     
            IDbOrderDetailsRepository orderDetailsRepository,
           IApiExtractor<Product> productApiExtractor,
           IApiExtractor<Customer> customerApiExtractor,
               ITempFileSaver fileSaver



            )
        {
            _productApiExtractor = productApiExtractor;
            _customerApiExtractor = customerApiExtractor;

           
            _orderDetailsRepository= orderDetailsRepository;
            _tempFileSaver= fileSaver;
        }

        public async Task Extract()
        {
            // From CSV
            var products = await new CsvExtractor<ProductCsvModel>().ExtractAsync("Data/Input/products.csv");
            var clients = await new CsvExtractor<CustomerCsvModel>().ExtractAsync("Data/Input/customers.csv");
            var sales = await new CsvExtractor<OrderCsvModel>().ExtractAsync("Data/Input/orders.csv");

            // From API
            var apiProducts = await _productApiExtractor.ExtractAsync("https://localhost:7027/api/v1/products");
            var apiCustomers = await _customerApiExtractor.ExtractAsync("https://localhost:7027/api/v1/customers");

            // From Database
            var orderDetails = await _orderDetailsRepository.GetAllListAsync();

            // ===== REPORTE =====
            var report = new StringBuilder();

            report.AppendLine("===== ETL EXTRACTION REPORT =====");
            report.AppendLine("");

            report.AppendLine("CSV SOURCE:");
            report.AppendLine($"- Products: {products.Count()}");
            report.AppendLine($"- Customers: {clients.Count()}");
            report.AppendLine($"- Orders: {sales.Count()}");
            report.AppendLine("");

            report.AppendLine("API SOURCE:");
            report.AppendLine($"- Products: {apiProducts.Count()}");
            report.AppendLine($"- Customers: {apiCustomers.Count()}");
            report.AppendLine("");

            report.AppendLine("DATABASE SOURCE:");
            report.AppendLine($"- Order Details: {orderDetails.Count()}");
            report.AppendLine("");

            report.AppendLine("=================================");

            Console.WriteLine(report.ToString());

            // Guardar CSV
            await _tempFileSaver.SaveAsync(products, "products.json");
            await _tempFileSaver.SaveAsync(clients, "customers.json");
            await _tempFileSaver.SaveAsync(sales, "orders.json");

            // Guardar API
            await _tempFileSaver.SaveAsync(apiProducts, "api_products.json");
            await _tempFileSaver.SaveAsync(apiCustomers, "api_customers.json");

            // Guardar DB
            await _tempFileSaver.SaveAsync(orderDetails, "order_details.json");
        }
    }
}

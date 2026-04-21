using ETL.Application.Helpers;
using ETL.Application.Interfaces;
using ETL.Core.Entities.Csv;
using ETL.Core.Interfaces.Dwh;
using proceso_etl.Entities.Db.fact;
using proceso_etl.Entities.Dwh.dim;
using proceso_etl.Entities.Dwh.fact;

namespace ETL.Application.Services
{
    public class DataWhHandler : IDataWhHandler
    {
        private readonly IDwCustomerRepository _dwCustomerRepository;
        private readonly IDwTimeRepository _dwTimeRepository;
        private readonly IDwOrderStatusRepository _dwOrderStatusRepository;
        private readonly IDwProductRepository _dwProductRepository;
        private readonly IDwLocationRepository _dwLocationRepository;
        private readonly IStagingReader _staging;
        private readonly IDwSaleRepository _dwSaleRepository;

        public DataWhHandler(
            IDwCustomerRepository dwCustomerRepository,
            IDwSaleRepository dwSaleRepository,
            IDwTimeRepository dwTimeRepository,
            IDwOrderStatusRepository dwOrderStatusRepository,
            IDwProductRepository dwProductRepository,
            IDwLocationRepository dwLocationRepository,
            IDwSaleRepository wSaleRepository,
            IStagingReader staging
        )
        {
            _dwCustomerRepository = dwCustomerRepository;
            _dwTimeRepository = dwTimeRepository;
            _dwOrderStatusRepository = dwOrderStatusRepository;
            _dwProductRepository = dwProductRepository;
            _dwLocationRepository = dwLocationRepository;
            _staging = staging;
            _dwSaleRepository= dwSaleRepository;
        }

        // =============================
        // LOGGER SIMPLE
        // =============================
        private void Log(string message)
        {
            Console.WriteLine($"[INFO] {DateTime.Now}: {message}");
        }

        private void LogError(string message)
        {
            Console.WriteLine($"[ERROR] {DateTime.Now}: {message}");
        }

        // =============================
        // MÉTODO PRINCIPAL
        // =============================
        public async Task RunAsync()
        {
            Log("Inicio del proceso ETL");

            var customers = await _staging.GetCustomersAsync();
            var products = await _staging.GetProductsAsync();
            var orders = await _staging.GetOrdersAsync();
            var details = await _staging.GetOrderDetailsAsync();

            await LoadLocations(customers);
            await LoadCustomers(customers);
            await LoadProducts(products);
            await LoadOrderStatus(orders);
            await LoadTime(orders);
            await LoadSales(orders,details);
            Log("Proceso ETL finalizado");
        }

        // =============================
        // DIM: LOCATION
        // =============================
        private async Task LoadLocations(IEnumerable<CustomerCsvModel> customers)
        {
            Log("Cargando dimensiones: Location");

            var locations = customers
                .Where(c =>
                    NormalizerHelper.IsValidString(c.Country) &&
                    NormalizerHelper.IsValidString(c.City))
                .Select(c => new Location
                {
                    CountryName = NormalizerHelper.NormalizeText(c.Country),
                    CityName = NormalizerHelper.NormalizeText(c.City),
                    RegionName = null
                })
                .DistinctBy(l => new { l.CountryName, l.CityName })
                .ToList();

            await _dwLocationRepository.InsertBulkAsync(locations);

            Log($"Locations insertadas: {locations.Count}");
        }

        // =============================
        // DIM: CUSTOMER
        // =============================
        private async Task LoadCustomers(IEnumerable<CustomerCsvModel> customers)
        {
            Log("Cargando dimensiones: Customer");

            var locations = await _dwLocationRepository.GetAllListAsync();

            var cleanCustomers = new List<Customer>();

            foreach (var c in customers)
            {
                if (!NormalizerHelper.IsValidNumber(c.CustomerID) ||
                    !NormalizerHelper.IsValidString(c.FirstName))
                    continue;

                var location = locations.FirstOrDefault(l =>
                    l.CountryName == NormalizerHelper.NormalizeText(c.Country) &&
                    l.CityName == NormalizerHelper.NormalizeText(c.City));

                if (location == null)
                {
                    LogError($"Location no encontrada para Customer {c.CustomerID}");
                    continue;
                }

                cleanCustomers.Add(new Customer
                {
                    CustomerId = c.CustomerID,
                    FullName = NormalizerHelper.ToTitleCase($"{c.FirstName} {c.LastName}"),
                    LocationId = location.LocationId,
                    RegistrationDate = DateOnly.FromDateTime(DateTime.Now)
                });
            }

            await _dwCustomerRepository.InsertBulkAsync(cleanCustomers);

            Log($"Customers insertados: {cleanCustomers.Count}");
        }

        // =============================
        // DIM: PRODUCT
        // =============================
        private async Task LoadProducts(IEnumerable<ProductCsvModel> products)
        {
            Log("Cargando dimensiones: Product");

            var clean = products
                .Where(p =>
                    NormalizerHelper.IsValidString(p.ProductName) &&
                    NormalizerHelper.IsValidNumber(p.Price))
                .Select(p => new Product
                {
                    ProductId = p.ProductID,
                    ProductName = NormalizerHelper.NormalizeText(p.ProductName),
                    CategoryName = NormalizerHelper.NormalizeText(p.Category),
                    StandardPrice = p.Price
                })
                .DistinctBy(p => p.ProductId)
                .ToList();

            await _dwProductRepository.InsertBulkAsync(clean);

            Log($"Products insertados: {clean.Count}");
        }

        // =============================
        // DIM: ORDER STATUS
        // =============================
        private async Task LoadOrderStatus(IEnumerable<OrderCsvModel> orders)
        {
            Log("Cargando dimensiones: OrderStatus");

            var statuses = orders
                .Where(o => NormalizerHelper.IsValidString(o.Status))
                .Select(o => NormalizerHelper.NormalizeText(o.Status))
                .Distinct()
                .Select((s, i) => new OrderStatus
                {
                    StatusId = i + 1,
                    StatusName = s
                })
                .ToList();

            await _dwOrderStatusRepository.InsertBulkAsync(statuses);

            Log($"Estados insertados: {statuses.Count}");
        }

        // =============================
        // DIM: TIME
        // =============================
        private async Task LoadTime(IEnumerable<OrderCsvModel> orders)
        {
            Log("Cargando dimensiones: Time");

            var times = orders
                .Select(o => NormalizerHelper.ParseDate(o.OrderDate))
                .Where(d => d.HasValue)
                .Select(d => d.Value)
                .Distinct()
                .Select(d => new Time
                {
                    FullDate = d,
                    DayNumber = d.Day,
                    MonthNumber = d.Month,
                    MonthName = d.ToString("MMMM"),
                    QuarterNumber = (d.Month - 1) / 3 + 1,
                    YearNumber = d.Year
                })
                .ToList();

            await _dwTimeRepository.InsertBulkAsync(times);

            Log($"Fechas insertadas: {times.Count}");
        }


        // =============================
        // FACT: SALES
        // =============================
        private async Task LoadSales(
            IEnumerable<OrderCsvModel> orders,
            IEnumerable<OrderDetail> details)
        {
            Log("Cargando tabla de hechos: Sales");

            var times = await _dwTimeRepository.GetAllListAsync();
            var statuses = await _dwOrderStatusRepository.GetAllListAsync();
            var customers = await _dwCustomerRepository.GetAllListAsync();

            var sales = new List<Sale>();

            foreach (var o in orders)
            {
                var date = NormalizerHelper.ParseDate(o.OrderDate);
                if (!date.HasValue)
                {
                    LogError($"Fecha inválida en Order {o.OrderID}");
                    continue;
                }

                var time = times.FirstOrDefault(t => t.FullDate == date.Value);
                var status = statuses.FirstOrDefault(s =>
                    s.StatusName == NormalizerHelper.NormalizeText(o.Status));
                var customer = customers.FirstOrDefault(c =>
                    c.CustomerId == o.CustomerID);

                if (time == null || status == null || customer == null)
                {
                    LogError($"Datos incompletos en Order {o.OrderID}");
                    continue;
                }

                var orderDetails = details.Where(d => d.OrderId == o.OrderID);

                foreach (var d in orderDetails)
                {
                    if (!NormalizerHelper.IsValidNumber(d.Quantity) ||
                        !NormalizerHelper.IsValidNumber(d.UnitPrice))
                        continue;

                    sales.Add(new Sale
                    {
                        ProductId = d.ProductId,
                        CustomerId = customer.CustomerId,
                        TimeId = time.TimeId,
                        StatusId = status.StatusId,
                        LocationId = customer.LocationId,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        TotalAmount = d.Quantity * d.UnitPrice
                    });
                }
            }

            await _dwSaleRepository.InsertBulkAsync(sales);

            Log($"Ventas insertadas: {sales.Count}");
        }
    }
}
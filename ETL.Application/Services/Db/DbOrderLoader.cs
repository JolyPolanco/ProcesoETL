using ETL.Application.Interfaces.Db;
using ETL.Core.Entities.Csv;
using ETL.Core.Interfaces.Db;
using Microsoft.EntityFrameworkCore;
using proceso_etl.Entities.Db.dim;
using proceso_etl.Entities.Db.fact;
using proceso_etl.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Application.Services.Db
{
    public class DbOrderLoader : IDbOrderLoader
    {
        private readonly IDbCustomerRepository _customerRepository;
        private readonly IDbOrderRepository _orderRepository;
        private readonly IDbOrderStatusRepository _orderStatusRepository;
        private readonly IDbProductRepository _productRepository;
        private readonly IDbOrderDetailsRepository _orderDetailsRepository;

        public DbOrderLoader(IDbCustomerRepository customerRepository, IDbOrderStatusRepository orderStatusRepository, IDbProductRepository productRepository, IDbOrderRepository orderRepository , IDbOrderDetailsRepository orderDetailsRepository )
        {
            _customerRepository = customerRepository;
            _orderRepository= orderRepository;
            _orderStatusRepository= orderStatusRepository;
            _productRepository= productRepository;
            _orderDetailsRepository=    orderDetailsRepository;




        }
        public  async Task LoadAsync()
        {
            var basePath = AppContext.BaseDirectory;
            var inputPath = Path.Combine(basePath, "Data", "Input");

            // Obtener clientes existentes
            var clients = await _customerRepository.GetAllQuery()
                .Select(x => x.CustomerId)
                .ToHashSetAsync();

            // Leer CSV y filtrar por clientes válidos
            var ordersCsvReader = new CsvExtractor<OrderCsvModel>();
            var ordersCsv = await ordersCsvReader
                .ExtractAsync(Path.Combine(inputPath, "orders.csv"));

            ordersCsv= ordersCsv.Where(r => clients.Contains(r.CustomerID))
                .ToList();

            // =========================
            // PROCESAR ORDER STATUS
            // =========================
            var statusNames = ordersCsv.Select(p => p.Status.Trim()).Distinct().ToList();
            var existingStatuses = await _orderStatusRepository.GetAllQuery()
                .Where(s => statusNames.Contains(s.Name))
                .ToListAsync();

            var existingStatusNames = existingStatuses.Select(s => s.Name).ToHashSet();
            var newStatuses = statusNames
                .Where(name => !existingStatusNames.Contains(name))
                .Select(name => new OrderStatus { Name = name })
                .ToList();

            if (newStatuses.Any())
                await _orderStatusRepository. InsertBulkAsync(newStatuses);

            var statusDictionary = await _orderStatusRepository.GetAllQuery()
                .Where(s => statusNames.Contains(s.Name))
                .ToDictionaryAsync(s => s.Name, s => s.StatusId);

            // =========================
            // CREAR ÓRDENES
            // =========================
            var orders = ordersCsv
                .Where(csv => DateTime.TryParse(csv.OrderDate, out _))
                .Select(csv => new Order
                {
                    CustomerId = csv.CustomerID,
                    OrderDate = DateTime.Parse(csv.OrderDate),
                    StatusId = statusDictionary[csv.Status.Trim()]
                })
                .ToList();

            if (orders.Any())
            {
                await _orderRepository.InsertBulkAsync(orders, true);
            }

            // =========================
            // CARGAR DETALLES DE ÓRDENES
            // =========================
            var orderIds = orders.Select(o => o.OrderId).ToHashSet();
            var products = await _productRepository.GetAllQuery().Select(p => p.ProductId).ToHashSetAsync();

            var reader = new CsvExtractor<OrderDetailsCsvModel>();
            var detailsCsv = await  reader.ExtractAsync(Path.Combine(inputPath, "order_details.csv"));
            detailsCsv = detailsCsv.ToList();

            // Filtrar solo registros válidos y eliminar duplicados en el CSV
            var validDetails = detailsCsv
                .Where(d => orderIds.Contains(d.OrderID) && products.Contains(d.ProductID))
                .GroupBy(d => new { d.OrderID, d.ProductID })
                .Select(g => g.First())
                .ToList();

            // Filtrar detalles que ya existen en la base de datos
            var existingKeys = await _orderDetailsRepository.GetAllQuery()
                .Select(od => new { od.OrderId, od.ProductId })
                .ToListAsync();

            var existingKeysHash = existingKeys
                .Select(k => new { OrderID = k.OrderId, ProductID = k.ProductId })
                .ToHashSet();

            // Precalcular precios en un diccionario
            var productDictionary = await _productRepository.GetAllQuery()
                .ToDictionaryAsync(p => p.ProductId, p => p.Price);

            // Crear lista de OrderDetail sin usar await dentro de LINQ
            var orderDetails = validDetails
                .Where(d => !existingKeysHash.Contains(new { d.OrderID, d.ProductID }))
                .Select(d => new OrderDetail
                {
                    OrderId = d.OrderID,
                    ProductId = d.ProductID,
                    Quantity = d.Quantity,
                    UnitPrice = productDictionary[d.ProductID],
                    TotalPrice = productDictionary[d.ProductID] * d.Quantity
                })
                .ToList();

            if (orderDetails.Any())
                await _orderDetailsRepository.InsertBulkAsync(orderDetails);
        }
    }
}

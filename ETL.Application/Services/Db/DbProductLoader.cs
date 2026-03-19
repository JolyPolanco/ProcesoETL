using DocumentFormat.OpenXml.InkML;
using ETL.Application.Interfaces.Db;
using ETL.Core.Entities.Csv;
using ETL.Core.Interfaces.Db;
using Microsoft.EntityFrameworkCore;
using proceso_etl.Entities.Db.dim;
using proceso_etl.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Application.Services.Db
{

   
    public class DbProductLoader : IDbProductLoader
    {
        private readonly IDbProductRepository _productRepository;
        private readonly IDbCategoryRepository _categoryRepository;
        static string basePath = AppContext.BaseDirectory;
        static string inputPath = Path.Combine(basePath, "Data", "Input");
        public DbProductLoader(IDbProductRepository productRepository, IDbCategoryRepository categoryRepository)
        {

            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }
        public async Task LoadAsync()
        {
            //Load categories
            string basePath = AppContext.BaseDirectory;
            string inputPath = Path.Combine(basePath, "Data", "Input");
            var ProductCsvReader = new CsvExtractor<ProductCsvModel>();

            var productsCsvList = await ProductCsvReader.ExtractAsync(Path.Combine(inputPath, "products.csv"));

            var categoriasArchivo = productsCsvList
            .Select(p => p.Category.Trim())
            .Distinct()
            .ToList();

            var categoriasExistentes = await _categoryRepository.GetAllQuery()
                .Where(c => categoriasArchivo.Contains(c.Name))
                .ToListAsync();

            var nombresExistentes = categoriasExistentes
            .Select(c => c.Name)
            .ToHashSet();

            var nuevasCategorias = categoriasArchivo
              .Where(nombre => !nombresExistentes.Contains(nombre))
              .Select(nombre => new Category { Name = nombre })
              .ToList();



            //Insertar las categorias
            if (nuevasCategorias.Any())
            {
                await _categoryRepository.InsertBulkAsync(nuevasCategorias, true);
              
            }


            var todasCategorias = await _categoryRepository.GetAllQuery()
                .ToListAsync();

            var diccionarioCategorias = await _categoryRepository.GetAllQuery()
         .Where(c => categoriasArchivo.Contains(c.Name))
         .ToDictionaryAsync(c => c.Name, c => c.CategoryId);

            //Crear lista de productos
            var productsFinal = productsCsvList.Select(p => new Product
            {
                ProductName = p.ProductName,
                Price = p.Price,
                CategoryId = diccionarioCategorias[p.Category]
            }).ToList();

            //Insertar los productos 
            await _productRepository.InsertBulkAsync(productsFinal);
        }
    }
}

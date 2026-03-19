using ETL.Core.Interfaces.Db;
using Microsoft.AspNetCore.Mvc;

namespace ETL.API.Controllers.v1
{
    /// <summary>
    /// Provides operations for retrieving product data from the data source.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IDbProductRepository _productRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductsController"/> class.
        /// </summary>
        /// <param name="productRepository">Repository used to access product data.</param>
        public ProductsController(IDbProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        /// <summary>
        /// Retrieves a list of products from the data source.
        /// </summary>
        /// <returns>
        /// A collection of product records including identification, category, pricing, and stock information.
        /// </returns>
        /// <remarks>
        /// Each product contains:
        /// - ProductId: Unique identifier of the product  
        /// - ProductName: Name of the product  
        /// - CategoryId: Category identifier  
        /// - Price: Product price  
        /// - Stock: Available stock quantity  
        /// </remarks>
        /// <response code="200">Returns the list of products</response>
        /// <response code="500">Internal server error</response>
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            var products = await _productRepository.GetAllListAsync();
            return Ok(products);
        }
    }
}
using ETL.Core.Interfaces.Db;
using Microsoft.AspNetCore.Mvc;

namespace ETL.API.Controllers.v1
{
    /// <summary>
    /// Provides operations for retrieving customer data from the data source.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly IDbCustomerRepository _customerRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomersController"/> class.
        /// </summary>
        /// <param name="customerRepository">Repository used to access customer data.</param>
        public CustomersController(IDbCustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        /// <summary>
        /// Retrieves all customers from the data source.
        /// </summary>
        /// <returns>
        /// A collection of customer records including identification and contact information.
        /// </returns>
        /// <remarks>
        /// Each customer contains:
        /// - CustomerId: Unique identifier of the customer  
        /// - FirstName: First name of the customer  
        /// - LastName: Last name of the customer  
        /// - Email: Email address  
        /// - CityId: Associated city identifier  
        /// </remarks>
        /// <response code="200">Returns the list of customers</response>
        /// <response code="500">Internal server error</response>
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerRepository.GetAllListAsync();
            return Ok(customers);
        }
    }
}
using Customer.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Customer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(ICustomerService customerService, ILogger<CustomersController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Models.Customer>>> GetAllCustomers()
        {
            _logger.LogInformation("GET: All customers requested");
            var customers = await _customerService.GetAllCustomersAsync();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Models.Customer>> GetCustomerById(int id)
        {
            _logger.LogInformation($"GET: Customer {id} requested");
            var customer = await _customerService.GetCustomerByIdAsync(id);

            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            return Ok(customer);
        }

        [HttpGet("email/{email}")]
        public async Task<ActionResult<Models.Customer>> GetCustomerByEmail(string email)
        {
            _logger.LogInformation($"GET: Customer by email {email} requested");
            var customer = await _customerService.GetCustomerByEmailAsync(email);

            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            return Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<Models.Customer>> CreateCustomer([FromBody] Models.Customer customer)
        {
            _logger.LogInformation($"POST: Creating customer {customer.Email}");

            try
            {
                var createdCustomer = await _customerService.CreateCustomerAsync(customer);
                return CreatedAtAction(nameof(GetCustomerById), new { id = createdCustomer.Id }, createdCustomer);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] Models.Customer customer)
        {
            _logger.LogInformation($"PUT: Updating customer {id}");

            try
            {
                var updatedCustomer = await _customerService.UpdateCustomerAsync(id, customer);
                return Ok(updatedCustomer);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            _logger.LogInformation($"DELETE: Customer {id} requested");

            var result = await _customerService.DeleteCustomerAsync(id);

            if (!result)
                return NotFound(new { message = "Customer not found" });

            return NoContent();
        }
    }
}

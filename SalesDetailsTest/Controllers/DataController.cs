using Microsoft.AspNetCore.Mvc;
using SalesDetailsTest.Data;
using SalesDetailsTest.Services;

namespace SalesDetailsTest.Controllers
{
    [ApiController]
    [Route("api/data")]
    public class DataController : ControllerBase
    {
        private readonly CsvImport _service;
        public DataController(CsvImport service)
        {
            _service = service;
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            await _service.ImportAsync("sales.csv");
            return Ok(new { message = "data refresh complete" });
        }
        [ApiController]
        [Route("api/customers")]
        public class CustomersController : ControllerBase
        {
            private readonly SalesDbContext _context;

            public CustomersController(SalesDbContext context)
            {
                _context = context;
            }

            [HttpGet]
            public IActionResult GetCustomers()
            {
                return Ok(_context.Customer.ToList());
            }
        }

    }
}


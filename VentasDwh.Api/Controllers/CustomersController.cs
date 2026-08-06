using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using VentasDwh.Api.model;
using VentasDwh.Api.Repository;

namespace VentasDwh.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomersRepository _repository;
        private readonly ILogger<CustomersController> _logger;

        // Inyección de dependencias
        public CustomersController(ICustomersRepository repository, ILogger<CustomersController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // GET: api/customers
        [HttpGet]
        public async Task<ActionResult<List<Customers>>> GetCustomersAsync()
        {
            try
            {
                var clientes = await _repository.GetCustomersAsync().ConfigureAwait(false);
                return Ok(clientes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando la solicitud GET en CustomersController");
                return StatusCode(500, "Ocurrió un error al consultar los clientes.");
            }
        }
    }
}


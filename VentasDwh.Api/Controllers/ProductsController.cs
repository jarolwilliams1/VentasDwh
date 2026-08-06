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
            public class ProductsController : ControllerBase
    {
        private readonly IProductsRepository _repository;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductsRepository repository, ILogger<ProductsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<List<Products>>> GetProductsAsync()
        {
            try
            {
                var products = await _repository.GetProductsAsync().ConfigureAwait(false);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando GET /api/products");
                return StatusCode(500, "Ocurrió un error al consultar los productos.");
            }
        }

        // GET: api/products/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Products>> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await _repository.GetProductByIdAsync(id).ConfigureAwait(false);
                if (product == null) return NotFound();
                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando GET /api/products/{id}", id);
                return StatusCode(500, "Ocurrió un error al consultar el producto.");
            }
        }
    }
}

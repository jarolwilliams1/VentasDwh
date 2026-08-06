using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using VentasDwh.Api.model;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

    using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace VentasDwh.Api.Repository
{
    public class ProductsRepository : IProductsRepository
    {
        private readonly VentasDwhConnection _connection;
        private readonly ILogger<ProductsRepository> _logger;

        public ProductsRepository(VentasDwhConnection connection, ILogger<ProductsRepository> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        public async Task<List<Products>> GetProductsAsync()
        {
            var lista = new List<Products>();

            try
            {
                using var conn = _connection.ObtenerConexion();
                await conn.OpenAsync().ConfigureAwait(false);

                const string query = "SELECT ProductID, Name, Description, Price, Stock, CategoryID FROM Products";
                using var cmd = new SqlCommand(query, conn);
                using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);

                while (await reader.ReadAsync().ConfigureAwait(false))
                {
                    lista.Add(new Products
                    {
                        ProductID = reader["ProductID"] != DBNull.Value ? Convert.ToInt32(reader["ProductID"]) : 0,
                        Name = reader["Name"]?.ToString(),
                        Description = reader["Description"]?.ToString(),
                        Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m,
                        Stock = reader["Stock"] != DBNull.Value ? Convert.ToInt32(reader["Stock"]) : 0,
                        CategoryID = reader["CategoryID"] != DBNull.Value ? Convert.ToInt32(reader["CategoryID"]) : 0
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo productos");
            }

            return lista;
        }

        public async Task<Products?> GetProductByIdAsync(int productId)
        {
            try
            {
                using var conn = _connection.ObtenerConexion();
                await conn.OpenAsync().ConfigureAwait(false);

                const string query = "SELECT ProductID, Name, Description, Price, Stock, CategoryID FROM Products WHERE ProductID = @ProductID";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);

                if (await reader.ReadAsync().ConfigureAwait(false))
                {
                    return new Products
                    {
                        ProductID = reader["ProductID"] != DBNull.Value ? Convert.ToInt32(reader["ProductID"]) : 0,
                        Name = reader["Name"]?.ToString(),
                        Description = reader["Description"]?.ToString(),
                        Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m,
                        Stock = reader["Stock"] != DBNull.Value ? Convert.ToInt32(reader["Stock"]) : 0,
                        CategoryID = reader["CategoryID"] != DBNull.Value ? Convert.ToInt32(reader["CategoryID"]) : 0
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo producto por id {ProductID}", productId);
            }

            return null;
        }
    }
}

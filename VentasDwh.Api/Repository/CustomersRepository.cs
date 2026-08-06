using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using VentasDwh.Api.model;

namespace VentasDwh.Api.Repository
{
    public class CustomersRepository : ICustomersRepository
    {
        private readonly VentasDwhConnection _connection;
        private readonly ILogger<CustomersRepository> _logger;

        public CustomersRepository(VentasDwhConnection connection, ILogger<CustomersRepository> ilogger)
        {
            _connection = connection;
            _logger = ilogger;
        }

        public async Task<List<Customers>> GetCustomersAsync()
        {
            var lista = new List<Customers>();

            try
            {
                using var connection = _connection.ObtenerConexion();
                await connection.OpenAsync().ConfigureAwait(false);

                const string query = "SELECT CustomerID, FirstName, LastName, Email, Phone, CityID FROM Customers";
                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

                while (await reader.ReadAsync().ConfigureAwait(false))
                {
                    var customer = new Customers
                    {
                        CustomerID = reader["CustomerID"] != DBNull.Value ? Convert.ToInt32(reader["CustomerID"]) : 0,
                        FirstName = reader["FirstName"]?.ToString(),
                        LastName = reader["LastName"]?.ToString(),
                        Email = reader["Email"]?.ToString(),
                        Phone = reader["Phone"]?.ToString(),
                        CityID = reader["CityID"] != DBNull.Value ? Convert.ToInt32(reader["CityID"]) : 0
                    };

                    lista.Add(customer);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo los clientes");
            }

            return lista;
        }
    }
}

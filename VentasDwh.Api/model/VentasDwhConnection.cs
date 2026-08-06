using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace VentasDwh.Api.model
{
    public class VentasDwhConnection
    {
        private readonly string _connectionString;

        public VentasDwhConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("VentasDwh")
                ?? "Server=localhost;Database=VentasDB;Integrated Security=True;TrustServerCertificate=True;";
        }

        // Retorna nueva instancia de SqlConnection (sin abrir)
        public SqlConnection ObtenerConexion() => new SqlConnection(_connectionString);
    }
}

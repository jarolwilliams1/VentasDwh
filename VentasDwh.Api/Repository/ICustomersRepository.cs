using VentasDwh.Api.model;


namespace VentasDwh.Api.Repository
{
    public interface ICustomersRepository
    {
        Task<List<Customers>> GetCustomersAsync();
    }
}

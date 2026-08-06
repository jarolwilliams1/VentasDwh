using System.Collections.Generic;
using System.Threading.Tasks;
using VentasDwh.Api.model;

namespace VentasDwh.Api.Repository
{
    public interface IProductsRepository
    {
        Task<List<Products>> GetProductsAsync();
        Task<Products?> GetProductByIdAsync(int productId);
    }
}

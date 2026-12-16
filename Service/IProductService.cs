using Enitity.Models;

namespace Service
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryId);
    }
}
using Enitity.Models;

namespace Repository
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryId);
    }
}
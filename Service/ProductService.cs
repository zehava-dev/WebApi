using Enitity.Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ProductService : IProductService
    {

        IProductRepository repository;
        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }

        public async Task<IEnumerable<Product>> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryId)
        {

            return await repository.Get(position,skip,desc,minPrice,maxPrice,categoryId);
        }
    }
}

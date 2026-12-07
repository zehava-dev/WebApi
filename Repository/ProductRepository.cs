using Enitity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        _330899386Context myShop;



        public ProductRepository(_330899386Context myShop)
        {
            this.myShop = myShop;

        }

        public async Task<List<Product> Items ,int totalCount> Get(int position , int skip ,string? desc, int? minPrice, int? maxPrice, int?[] categoryId)
        {


            var query = myShop.Products.Where(product =>
            (desc == null ? (true) : (product.Description.Contains(desc))
            && (minPrice == null ? (true) : (product.Price >= minPrice))
            && (maxPrice == null ? (true) : (product.Price >= maxPrice))
            && (categoryId.Length == 0 ? (true) : (categoryId.Contains(product.CategoryId))))).OrderBy(product => product.Price);

            Console.WriteLine(query.ToQueryString());
            List<Product> products = await query.Skip((position - 1) * skip);
            return await myShop.Products.ToListAsync();
        }

    }
}

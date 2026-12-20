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

        // position is the page number, starting at 1, and skip is the page size.
        public async Task<IEnumerable<Product>> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryId)
        {
            IQueryable<Product> products = myShop.Products.Include(product => product.Category);

            if (desc != null)
                products = products.Where(product => product.Description.Contains(desc));
            if (minPrice != null)
                products = products.Where(product => product.Price >= minPrice);
            if (maxPrice != null)
                products = products.Where(product => product.Price <= maxPrice);
            if (categoryId.Length > 0)
                products = products.Where(product => categoryId.Contains(product.CategoryId));

            products = products.OrderBy(product => product.Price).ThenBy(product => product.Id);

            bool isPaged = position > 0 && skip > 0;
            if (isPaged)
            {
                // Calculated as long because a very high page number would overflow an int.
                long offset = (position - 1L) * skip;
                products = products.Skip((int)Math.Min(offset, int.MaxValue)).Take(skip);
            }

            return await products.ToListAsync();
        }

    }
}

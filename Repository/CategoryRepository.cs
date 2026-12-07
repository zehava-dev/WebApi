using Enitity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        _330899386Context myShop;



        public CategoryRepository(_330899386Context myShop)
        {
            this.myShop = myShop;

        }

        public async Task<IEnumerable<Category>> Get()
        {


            return await myShop.Categories.ToListAsync();
        }

    }
}

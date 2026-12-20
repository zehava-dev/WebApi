using Enitity.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace Repository
{
    public class OrderRepository : IOrderRepository
    {
        _330899386Context myShop;



        public OrderRepository(_330899386Context myShop)
        {
            this.myShop = myShop;

        }

        public async Task<Order> Get(int id)
        {


            return await myShop.Orders.Include(order => order.OrderItems).FirstOrDefaultAsync(order => order.Id == id);
        }


        public async Task<Order> Post(Order order)
        {


            await myShop.Orders.AddAsync(order);

            await myShop.SaveChangesAsync();
            return order;


        }





    }
}

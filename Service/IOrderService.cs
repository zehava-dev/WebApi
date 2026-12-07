using Enitity.Models;

namespace Service
{
    public interface IOrderService
    {
        Task<Order> Get(int id);
        Task<Order> Post(Order order);
    }
}
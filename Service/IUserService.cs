using Enitity.Models;
using Enitity;

namespace Service
{
    public interface IUserService
    {
         Task<User> Get(int id);
         Task<User> Post(Enitity.LoginUser  user);
         Task<User> Post(User user);
        Task Put(int id, User user);
    }
}
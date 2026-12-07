using Enitity;
using Enitity.Models;

namespace Service
{
    public interface IUserService
    {
         Task<User> Get(int id);
         Task<User> Post(LoginUser user);
         Task<User> Post(User user);
        Task Put(int id, User user);
    }
}
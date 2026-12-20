using DTO;
using Enitity;
using Enitity.Models;

namespace Service
{
    public interface IUserService
    {
         Task<User> Get(int id);
         Task<User> Post(UserLoginDTO user);
         Task<User> Post(User user);
        Task<bool> Put(int id, User user);
    }
}
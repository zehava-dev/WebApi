using Enitity;
using Enitity.Models;

namespace Repository
{
    public interface IUserRepository
    {
        Task<User> Get(int id);
        Task<User> Post(LoginUser luser);
        Task<User> Post(User user);
         Task Put(int id, User userToUpdate);
    }
}
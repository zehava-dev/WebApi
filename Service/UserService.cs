using Enitity;
using Enitity.Models;


using System.Text.Json;
using Repository;

namespace Service
{
    public class UserService : IUserService
    {
       IUserRepository repository;
        public UserService(IUserRepository repository)
        {
            this.repository = repository;
        }

        public async Task<User> Get(int id)
        {

            return await repository.Get(id);
        }
        public async Task<User> Post(User user)
        {
            return await repository.Post(user);
        }
        public async Task<User> Post(Enitity.LoginUser user)
        {
            return await repository.Post(user);
        }
        public async Task  Put(int id, User user)
        {
           await repository.Put(id, user);
        }

    }
}

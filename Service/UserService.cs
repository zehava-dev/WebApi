using Enitity;
using Enitity.Models;
using DTO;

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
        public async Task<User> Post(UserLoginDTO user)
        {
            return await repository.Post(user);
        }
        public async Task<bool> Put(int id, User user)
        {
            return await repository.Put(id, user);
        }

    }
}

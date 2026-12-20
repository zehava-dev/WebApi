
using DTO;
using Enitity;
using Enitity.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;






namespace Repository
{
    

    public class UserRepository : IUserRepository

    {
        _330899386Context myShop;
        


        public UserRepository (_330899386Context myShop)
        {
            this.myShop = myShop;
           
        }

        public async Task<User> Get(int id)
        {


            return await myShop.Users.FindAsync(id);
        }

       
        public async Task<User> Post(User user)
        {
           

            await  myShop.Users.AddAsync(user);
            
            await myShop.SaveChangesAsync();
            return user;


        }

        public async Task<User> Post(UserLoginDTO luser)
        {
           

            return await myShop.Users.Where(user=>user.Email==luser.Email && user.Password==luser.Password).FirstOrDefaultAsync();


        }
        public async Task<bool> Put(int id, User userToUpdate)
        {
            bool userExists = await myShop.Users.AnyAsync(user => user.Id == id);
            if (!userExists)
                return false;

            userToUpdate.Id = id;
            myShop.Users.Update(userToUpdate);
            await myShop.SaveChangesAsync();
            return true;

        }

    }
}

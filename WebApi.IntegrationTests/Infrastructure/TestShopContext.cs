using Enitity.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApi.IntegrationTests.Infrastructure
{
    public class TestShopContext(DbContextOptions<_330899386Context> options) : _330899386Context(options)
    {
        // The base method always connects to the real shop database, so it must not be called.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }
    }
}

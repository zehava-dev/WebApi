using AutoMapper;
using DTO;
using Enitity.Models;

namespace WebApi.Tests.Mapping
{
    public class MappingTests
    {
        private static readonly DateOnly OrderDate = new(2026, 12, 20);

        private readonly IMapper mapper = TestMapper.Create();

        [Fact]
        public void Map_User_ReturnsAllResponseFields()
        {
            User user = new() { Id = 1, FirstName = "Dana", LastName = "Levi", Email = "dana@example.com", Password = "secret" };

            Assert.Equal(new UserResDTO(1, "Dana", "Levi", "dana@example.com"), mapper.Map<UserResDTO>(user));
        }

        [Fact]
        public void UserResDTO_Always_HasNoPassword()
        {
            Assert.DoesNotContain(
                typeof(UserResDTO).GetProperties(),
                property => property.Name.Contains("password", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public void Map_UserRequest_ReturnsAllEntityFields()
        {
            User user = mapper.Map<User>(new UserReqDTO("secret", "Dana", "Levi", "dana@example.com"));

            Assert.Equal("secret", user.Password);
            Assert.Equal("Dana", user.FirstName);
            Assert.Equal("Levi", user.LastName);
            Assert.Equal("dana@example.com", user.Email);
        }

        [Fact]
        public void Map_Product_ReturnsAllResponseFields()
        {
            Product product = new()
            {
                Id = 4,
                Name = "Lamp",
                Price = 90,
                Description = "Desk lamp",
                ImageUrl = "lamp.jpg",
                Category = new Category { CategoryName = "Lighting" }
            };

            Assert.Equal(
                new ProductResDTO(4, "Lamp", "Lighting", 90, "Desk lamp", "lamp.jpg"),
                mapper.Map<ProductResDTO>(product));
        }

        [Fact]
        public void Map_ProductWithoutCategoryOrPrice_ReturnsNullCategoryAndZeroPrice()
        {
            ProductResDTO response = mapper.Map<ProductResDTO>(new Product { Id = 4, Name = "Lamp" });

            Assert.Null(response.CategoryName);
            Assert.Equal(0, response.Price);
        }

        [Fact]
        public void Map_Category_ReturnsAllResponseFields()
        {
            Category category = new() { Id = 2, CategoryName = "Lighting" };

            Assert.Equal(new CategoryDTO(2, "Lighting"), mapper.Map<CategoryDTO>(category));
        }

        [Fact]
        public void Map_OrderRequest_ReturnsEntityWithDateAndItems()
        {
            Order order = mapper.Map<Order>(new OrderReqDTO(OrderDate, 180, 1, [new OrderItemDTO(4, 2)]));

            Assert.Equal(OrderDate, order.Date);
            Assert.Equal(180, order.Sum);
            Assert.Equal(1, order.UserId);
            OrderItem item = Assert.Single(order.OrderItems);
            Assert.Equal(4, item.ProductId);
            Assert.Equal(2, item.Quantity);
        }

        [Fact]
        public void Map_Order_ReturnsResponseWithDateAndItems()
        {
            Order order = new()
            {
                Id = 9,
                Date = OrderDate,
                Sum = 180,
                UserId = 1,
                OrderItems = [new OrderItem { ProductId = 4, Quantity = 2 }]
            };

            OrderResDTO response = mapper.Map<OrderResDTO>(order);

            Assert.Equal(9, response.Id);
            Assert.Equal(OrderDate, response.OrderDate);
            Assert.Equal(180, response.Sum);
            Assert.Equal(1, response.UserId);
            Assert.Equal(new OrderItemDTO(4, 2), Assert.Single(response.OrderItems));
        }

        [Fact]
        public void Map_OrderWithoutDateOrItems_ReturnsNullDateAndEmptyItems()
        {
            OrderResDTO response = mapper.Map<OrderResDTO>(new Order { Id = 9 });

            Assert.Null(response.OrderDate);
            Assert.Empty(response.OrderItems);
        }
    }
}

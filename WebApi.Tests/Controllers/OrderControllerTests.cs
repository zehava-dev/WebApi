using DTO;
using Enitity.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;
using WebApi.Tests.Mapping;

namespace WebApi.Tests.Controllers
{
    public class OrderControllerTests
    {
        private const int OrderId = 3;

        private readonly Mock<IOrderService> service = new();
        private readonly OrderController controller;

        public OrderControllerTests()
        {
            controller = new OrderController(service.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ExistingOrder_ReturnsOkWithOrder()
        {
            service.Setup(s => s.Get(OrderId)).ReturnsAsync(new Order { Id = OrderId });

            ActionResult<Order> result = await controller.Get(OrderId);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(OrderId, Assert.IsType<OrderResDTO>(ok.Value).Id);
        }

        [Fact]
        public async Task Get_MissingOrder_ReturnsNoContent()
        {
            service.Setup(s => s.Get(OrderId)).ReturnsAsync((Order)null!);

            ActionResult<Order> result = await controller.Get(OrderId);

            Assert.IsType<NoContentResult>(result.Result);
        }

        [Fact]
        public async Task Post_NewOrder_ReturnsCreatedOrder()
        {
            service.Setup(s => s.Post(It.IsAny<Order>()))
                .Callback<Order>(order => order.Id = OrderId)
                .ReturnsAsync((Order order) => order);

            ActionResult<Order> result = await controller.Post(new OrderReqDTO(null, 50, 1, [new OrderItemDTO(4, 2)]));

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrderController.Get), created.ActionName);
            Assert.Equal(OrderId, created.RouteValues!["id"]);
            OrderResDTO order = Assert.IsType<OrderResDTO>(created.Value);
            Assert.Equal(new OrderItemDTO(4, 2), Assert.Single(order.OrderItems));
        }
    }
}

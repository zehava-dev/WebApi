using AutoMapper;
using DTO;
using Enitity.Models;

namespace WebApi
{


    public sealed class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserResDTO>();
            CreateMap<UserReqDTO, User>();
            CreateMap<Product, ProductResDTO>()
                .ForCtorParam(nameof(ProductResDTO.ProductName), options => options.MapFrom(product => product.Name))
                .ForCtorParam(nameof(ProductResDTO.CategoryName), options => options.MapFrom(product => product.Category.CategoryName))
                .ForCtorParam(nameof(ProductResDTO.ImageName), options => options.MapFrom(product => product.ImageUrl));
            CreateMap<Category, CategoryDTO>();

            CreateMap<OrderItem, OrderItemDTO>().ReverseMap();
            CreateMap<Order, OrderResDTO>()
                .ForCtorParam(nameof(OrderResDTO.OrderDate), options => options.MapFrom(order => order.Date));


            CreateMap<OrderReqDTO, Order>()
                .ForMember(order => order.Date, options => options.MapFrom(request => request.OrderDate));




            //CreateMap<User, UserResDTO>()
            //    .ForCtorParam(
            //        nameof(UserResDTO.Name),
            //        options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"));
        }
    }

}

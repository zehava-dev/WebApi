using AutoMapper;
using DTO;
using Enitity.Models;
using Enitity.Models;
using static DTO.ProductDTO;

namespace WebApi
{


    public sealed class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserResDTO>();
            CreateMap<UserReqDTO, User>();
            CreateMap<Product, ProductResDTO>();
            CreateMap<Category, CategoryDTO>();

            CreateMap<OrderItem, OrderItemDTO>().ReverseMap();
            CreateMap<Order, OrderResDTO>();


            CreateMap<OrderReqDTO, Order>();




            //CreateMap<User, UserResDTO>()
            //    .ForCtorParam(
            //        nameof(UserResDTO.Name),
            //        options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"));
        }
    }

}

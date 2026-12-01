using AutoMapper;
using DTOs;
using entiti;

namespace api
{
    public class AutoMapper:Profile
    {
        public AutoMapper()
        {
            CreateMap<Category,DtoCategoryPresentation>();
            CreateMap<Order, DtoOrderForCreate>().ReverseMap();
            CreateMap<Order, DtoOrderPresentation>();
            CreateMap<OrderItem, DtoOrderItemForOrder>().ReverseMap();
            CreateMap<OrderItem, DtoOrderItemPresentation>();
            CreateMap<Product, DtoProductPresentation>();
            CreateMap<User, DtoUserById>().ReverseMap();
            CreateMap<User, DtoLoginUser>().ReverseMap();
            CreateMap<DtoUser, User>().ReverseMap();
        }
    }
}

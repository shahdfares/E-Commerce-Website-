using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.DTOs.Basket;
using Talabat.Core.DTOs.Orders;
using Talabat.Core.DTOs.Products;
using Talabat.Core.Entity.Basket;
using Talabat.Core.Entity.OrderAggregate;
using Talabat.Core.Entity.Products;

using OrderAddress = Talabat.Core.Entity.OrderAggregate.Address;
using IdentityAddress = Talabat.Core.Entity.Identity.Address;

namespace Talabat.Core.DTOs.Helper
{
    public class MappingProfile : Profile
    {
       
        public MappingProfile()
        {
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(P => P.Brand, O => O.MapFrom(P => P.Brand.Name))
                .ForMember(P => P.Category, O => O.MapFrom(P => P.Category.Name))
                .ForMember(P => P.PictureUrl, O => O.MapFrom<ProductPictureURlResolver>());

            CreateMap<CustometBasketDto,CustomerBasket>();
            CreateMap<BasketItemsDto, BasketItems>();

            CreateMap<AddressDTO, OrderAddress>();
            CreateMap<IdentityAddress, AddressDTO>().ReverseMap();



            CreateMap<Order, OrderToReturnDto>()
                  .ForMember(O => O.DeliveyMethod, O => O.MapFrom(O => O.DeliveryMethod.ShortName))
                  .ForMember(O => O.DeliveyMethodCost, O => O.MapFrom(O => O.DeliveryMethod.Cost));

            CreateMap<OrderItems, OrderItemsDto>()
                .ForMember(O => O.ProductId, O => O.MapFrom(O => O.Product.ProductId))
                .ForMember(O => O.ProductName, O => O.MapFrom(O => O.Product.ProductName))
                .ForMember(O => O.PictureUrl, O => O.MapFrom(O => O.Product.PictureUrl))
                .ForMember(P => P.PictureUrl, O => O.MapFrom<OrderItemsPictureUrlResolver>()); ;
                


            ;        }
    }
}

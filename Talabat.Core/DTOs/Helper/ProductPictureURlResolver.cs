using AutoMapper;
using Talabat.Core.DTOs.Products;
using Talabat.Core.Entity.Products;
using Microsoft.Extensions.Configuration;


namespace Talabat.Core.DTOs.Helper
{
    public class ProductPictureURlResolver : IValueResolver<Product, ProductToReturnDto, string>
    {
        private readonly IConfiguration _configuration;

        public ProductPictureURlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
                return $"{_configuration["ApiBaseUrl"]}/{source.PictureUrl}";
           
            return string.Empty ;
        }
    }
}

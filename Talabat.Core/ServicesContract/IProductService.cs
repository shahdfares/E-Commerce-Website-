using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.DTOs.Helper;
using Talabat.Core.DTOs.Products;
using Talabat.Core.Entity.Products;
using Talabat.Core.Specification.ProductSpecs;

namespace Talabat.Core.ServicesContract
{
    public interface IProductService
    {
        Task<Pagination<ProductToReturnDto>> GetAllAsync(ProductSpecParams specParams);
        Task<ProductToReturnDto> GetEntityAsync(int? id);
        Task<IReadOnlyList<ProductBrand>> GetAllBransAsync();
        Task<IReadOnlyList<ProductCategory>> GetAllCategoriesAsync();
       
       
        
    }
}

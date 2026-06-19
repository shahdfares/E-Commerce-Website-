using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entity.Products;

namespace Talabat.Core.Specification.ProductSpecs
{
    public class ProductWithFilterationforCount : BaseSpecification<Product>
    {
        public ProductWithFilterationforCount(ProductSpecParams specParams)
            :base(P =>      (string.IsNullOrEmpty(specParams.Search) || P.Name.ToLower().Contains(specParams.Search)) &&
                            (!specParams.BrandId.HasValue || P.BrandId == specParams.BrandId.Value) &&
                            (!specParams.CategoryId.HasValue || P.CategoryId == specParams.CategoryId.Value)
            )
        {
            
        }
    }
}

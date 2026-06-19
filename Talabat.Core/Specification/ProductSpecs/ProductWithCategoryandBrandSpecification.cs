using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entity.Products;

namespace Talabat.Core.Specification.ProductSpecs
{
    public class ProductWithCategoryandBrandSpecification : BaseSpecification<Product>
    {
        // This Ctor Will be Used for Creating an object, That will be used for get all products
        public ProductWithCategoryandBrandSpecification(ProductSpecParams specParams)
            :base( P =>     (string.IsNullOrEmpty(specParams.Search) || P.Name.ToLower().Contains(specParams.Search)) &&
                            (!specParams.BrandId.HasValue || P.BrandId == specParams.BrandId.Value)  &&
                            (!specParams.CategoryId.HasValue || P.CategoryId == specParams.CategoryId.Value)
                )
                              
        {
            ApplyInclude();

            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort)
                {
                    case "PriceAsc":
                        AddOrederBy(P => P.Price);
                       break;

                    case "PriceDesc":
                        AddOrderByDesc(P => P.Price); 
                        break;

                    default:
                        AddOrederBy(P => P.Name);
                        break;
                }
            }
            else 
                AddOrederBy(P => P.Name);

            ApplyAPgination((specParams.PageIndex -1) * specParams.pageSize , specParams.pageSize );
        }


        public ProductWithCategoryandBrandSpecification(int? id) 
            : base(P => P.Id == id)
        {
            ApplyInclude();
        }

        private void ApplyInclude()
        {
            Include.Add(P => P.Brand);
            Include.Add(P => P.Category);
        }
    }
}

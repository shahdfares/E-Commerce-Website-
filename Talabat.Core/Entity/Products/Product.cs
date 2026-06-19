using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entity.Products
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }

        //Product & Brand 
        public int BrandId { get; set; }                      // Foreign Key
        public ProductBrand Brand { get; set; }              // Navagational Prop [ONE]

        // Product & Category
        public int CategoryId { get; set; }
        public ProductCategory Category { get; set; }       // Foreign Key
                                                            // Navagational Prop [ONE]

    }
}

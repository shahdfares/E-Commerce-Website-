using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Specification.ProductSpecs
{
    public class ProductSpecParams
    {
        private const int  MaxValue = 10;

        private int PageSize = 5;

        public int pageSize
        {
            get { return PageSize; }
            set { PageSize = value > MaxValue ? MaxValue : value; }
        }
        public int PageIndex { get; set; } = 1;

        public string? Sort { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
  
        private string? search;

        public string? Search
        {
            get { return search; }
            set { search = value?.ToLower(); }
        }





    }
}
